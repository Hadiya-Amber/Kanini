using OnlinePharmacyPortal.Services.Helpers;

class Program
{
    static void Main(string[] args)
    {
        var hashed = PasswordHasher.Hash("Admin@123");
        Console.WriteLine("Hashed Password: " + hashed);
    }
}

//class Program
//{
//    static void Main()
//    {
//        // 1. Path to an image on your machine
//        string filePath = @"C:\Users\HP\Desktop\images\Calpol.jpeg";

//        // 2. Read image as byte array
//        byte[] imageBytes = File.ReadAllBytes(filePath);

//        // 3. Convert byte[] to Base64 string (for sending in API)
//        string base64String = Convert.ToBase64String(imageBytes);

//        // 4. Print the Base64 string to console
//        Console.WriteLine("Copy this value for ImageData in your DTO:");
//        Console.WriteLine(base64String);

//        // 5. Optional: save re-converted image to verify
//        byte[] bytesFromBase64 = Convert.FromBase64String(base64String);
//        File.WriteAllBytes(@"C:\Users\HP\Desktop\images\Calpol.jpeg", bytesFromBase64);
//        Console.WriteLine("Image saved as example_copy.png");
//    }
//}

