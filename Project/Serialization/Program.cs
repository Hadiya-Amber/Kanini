using Newtonsoft.Json;

namespace Serialization {
    internal class Program
    {
        private static void Main(string[] args)
        {
            Account acc=new Account() { AccId = 101,Name="Amber",BranchName="Whitefield" };

            //Serialization-convert class object into JSON format(store in file)
            string json=JsonConvert.SerializeObject(acc);
            Console.WriteLine(json);

            //File concepts to store the object date(json format) in File
            FileStream fs = new FileStream("kaninisamp.txt", FileMode.OpenOrCreate);

            //StreamWriter sw=new StreamWriter(fs);
            //sw.WriteLine(json);
            StreamReader sr=new StreamReader(fs);
            Console.WriteLine(sr.ReadToEnd());

            Account accdeser=JsonConvert.DeserializeObject<Account>(json);
            Console.WriteLine(accdeser.AccId+" "+accdeser.Name+" "+accdeser.BranchName);
            //sw.Close();
            fs.Close();
        }
    }
}