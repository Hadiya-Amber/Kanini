namespace OnlinePharmacyPortal.Core.Common
{
    public static class Constants
    {
        public static class Roles
        {
            public const string Admin = "Admin";
            public const string Pharmacist = "Pharmacist";
            public const string Customer = "Customer";
        }

        public static class ErrorMessages
        {
            public const string CategoryNotFound = "Category not found";
            public const string MedicineNotFound = "Medicine not found";
            public const string UserNotFound = "User not found";
            public const string OrderNotFound = "Order not found";
            public const string PrescriptionNotFound = "Prescription not found";
            public const string ImageDataRequired = "Image data is required.";
            public const string NoMedicinesInCategory = "No medicines found in this category.";
            public const string InvalidCredentials = "Invalid email or password";
            public const string InvalidUserIdToken = "Invalid user ID in token";
        }

        public static class Routes
        {
            public const string ApiController = "api/[controller]";
            public const string IdParameter = "{id}";
            public const string ByCategoryId = "ByCategory/{categoryId}";
            public const string ByCategoryName = "ByCategoryName/{categoryName}";
            public const string Upload = "upload";
            public const string Verify = "verify/{id}";
            public const string Download = "download/{prescriptionId}";
            public const string RegisterCustomer = "register-customer";
            public const string RegisterPharmacist = "register-pharmacist";
            public const string Login = "login";
            public const string Profile = "profile";
        }

        public static class ContentTypes
        {
            public const string VarBinaryMax = "VARBINARY(MAX)";
        }
    }
}