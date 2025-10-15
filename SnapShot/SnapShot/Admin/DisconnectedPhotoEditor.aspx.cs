using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace SnapShot.Admin
{
    public partial class DisconnectedPhotoEditor : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["SnapShotCS"].ConnectionString;

        DataTable photoTable
        {
            get => ViewState["PhotoTable"] as DataTable;
            set => ViewState["PhotoTable"] = value;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPhotos();
            }
        }

        private void LoadPhotos()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(@"
                    SELECT P.PhotoID, P.PhotoTitle, P.PhotoPath, C.CategoryName
                    FROM PHOTOS P
                    INNER JOIN CATEGORIES C ON P.CategoryID = C.CategoryID", conn);

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dt.TableName = "Photos";

                gvPhotos.DataSource = dt;
                gvPhotos.DataBind();

                photoTable = dt; // Store in ViewState
            }
        }

        protected void gvPhotos_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvPhotos.EditIndex = e.NewEditIndex;
            gvPhotos.DataSource = photoTable;
            gvPhotos.DataBind();
        }

        protected void gvPhotos_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvPhotos.EditIndex = -1;
            gvPhotos.DataSource = photoTable;
            gvPhotos.DataBind();
        }

        protected void gvPhotos_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            int rowIndex = e.RowIndex;
            GridViewRow row = gvPhotos.Rows[rowIndex];

            int photoID = Convert.ToInt32(gvPhotos.DataKeys[rowIndex].Value);
            string newTitle = ((TextBox)row.Cells[2].Controls[0]).Text;
            string newCategory = ((TextBox)row.Cells[3].Controls[0]).Text;

            string newPath = null;
            FileUpload fu = (FileUpload)row.FindControl("fuPhoto");

            if (fu != null && fu.HasFile)
            {
                string ext = Path.GetExtension(fu.FileName);
                string fileName = Guid.NewGuid().ToString() + ext;
                string savePath = "~/Images/" + fileName;
                fu.SaveAs(Server.MapPath(savePath));
                newPath = savePath;
            }

            DataRow dr = photoTable.Select("PhotoID=" + photoID)[0];
            dr["PhotoTitle"] = newTitle;
            dr["CategoryName"] = newCategory;
            if (newPath != null)
                dr["PhotoPath"] = newPath;

            using (SqlConnection con = new SqlConnection(connStr))
            {
                con.Open();

                SqlCommand cmdCat = new SqlCommand("SELECT CategoryID FROM CATEGORIES WHERE CategoryName = @Name", con);
                cmdCat.Parameters.AddWithValue("@Name", newCategory);
                object catIdObj = cmdCat.ExecuteScalar();

                if (catIdObj != null)
                {
                    int catId = Convert.ToInt32(catIdObj);

                    SqlCommand cmdUpdate = new SqlCommand(@"
                        UPDATE PHOTOS 
                        SET PhotoTitle=@Title, CategoryID=@CatID" +
                        (newPath != null ? ", PhotoPath=@Path" : "") +
                        " WHERE PhotoID=@PhotoID", con);

                    cmdUpdate.Parameters.AddWithValue("@Title", newTitle);
                    cmdUpdate.Parameters.AddWithValue("@CatID", catId);
                    cmdUpdate.Parameters.AddWithValue("@PhotoID", photoID);
                    if (newPath != null)
                        cmdUpdate.Parameters.AddWithValue("@Path", newPath);

                    cmdUpdate.ExecuteNonQuery();
                }
            }

            gvPhotos.EditIndex = -1;
            gvPhotos.DataSource = photoTable;
            gvPhotos.DataBind();
        }

        protected void gvPhotos_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int photoID = Convert.ToInt32(gvPhotos.DataKeys[e.RowIndex].Value);

            using (SqlConnection con = new SqlConnection(connStr))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM PHOTOS WHERE PhotoID=@PhotoID", con);
                cmd.Parameters.AddWithValue("@PhotoID", photoID);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            LoadPhotos(); // Refresh ViewState and GridView
        }

        protected void btnExportXml_Click(object sender, EventArgs e)
        {
            if (photoTable == null || photoTable.Rows.Count == 0)
                LoadPhotos();

            if (photoTable != null && photoTable.Rows.Count > 0)
            {
                string path = Server.MapPath("~/App_Data/photos.xml");
                photoTable.WriteXml(path);
                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "✅ Exported to App_Data/photos.xml";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "❌ No data available to export.";
            }
        }

        protected void btnExportPdf_Click(object sender, EventArgs e)
        {
            if (photoTable == null || photoTable.Rows.Count == 0)
                LoadPhotos();

            if (photoTable != null && photoTable.Rows.Count > 0)
            {
                string pdfPath = Server.MapPath("~/App_Data/photos.pdf");

                using (FileStream stream = new FileStream(pdfPath, FileMode.Create))
                {
                    Document pdfDoc = new Document(PageSize.A4.Rotate(), 20f, 20f, 20f, 20f);
                    PdfWriter.GetInstance(pdfDoc, stream);
                    pdfDoc.Open();

                    // Add title
                    Paragraph title = new Paragraph("SnapShot Photo Export", FontFactory.GetFont("Arial", 16, Font.BOLD));
                    title.Alignment = Element.ALIGN_CENTER;
                    pdfDoc.Add(title);
                    pdfDoc.Add(new Paragraph("Exported on: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt")));
                    pdfDoc.Add(new Paragraph(" ")); // spacing

                    // Create table with column count
                    PdfPTable pdfTable = new PdfPTable(photoTable.Columns.Count);
                    pdfTable.WidthPercentage = 100;

                    // Add headers
                    foreach (DataColumn column in photoTable.Columns)
                    {
                        PdfPCell header = new PdfPCell(new Phrase(column.ColumnName, FontFactory.GetFont("Arial", 10, Font.BOLD)));
                        header.BackgroundColor = BaseColor.LIGHT_GRAY;
                        pdfTable.AddCell(header);
                    }

                    // Add data
                    foreach (DataRow row in photoTable.Rows)
                    {
                        foreach (var item in row.ItemArray)
                        {
                            pdfTable.AddCell(new Phrase(item?.ToString(), FontFactory.GetFont("Arial", 10)));
                        }
                    }

                    pdfDoc.Add(pdfTable);
                    pdfDoc.Close();
                }

                lblMessage.ForeColor = System.Drawing.Color.Green;
                lblMessage.Text = "✅ PDF exported successfully to App_Data/photos.pdf";
            }
            else
            {
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = "❌ No photo data available to export.";
            }
        }
    }
}
