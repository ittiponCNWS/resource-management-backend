namespace ManagementApp.Constants
{
    public static class ValidationMessages
    {

        public const string OBJECT_NOTFOUND = "Data was not found!";

        public static string Required(string fieldName) =>
            $"{fieldName} is required.";

        public static string MustBeNumeric(string fieldName) =>
            $"{fieldName} must contain only numeric characters.";

        public static string PayloadIsNull(string entityName) =>
            $"Payload is null. Can't create {entityName}.";
        public static string MustMoreThanCharector(string entityName, int number) =>
            $"{entityName} must be more than {number} characters.";

    }
}