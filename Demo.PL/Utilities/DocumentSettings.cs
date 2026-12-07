namespace Demo.PL.Utilities
{
    public static class DocumentSettings
    {
        public static string UploadFile(IFormFile file, string folderName)
        {
            // Images
            // 1. Create FolderPath
            //string folderPath = Directory.GetCurrentDirectory() + @"wwwroot\Files" + folderName;
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Files", folderName);
            // 2. Create a Unique File Name
            string fileName = $"{Guid.NewGuid()}-{file.FileName}";
            // 3. Create File Path
            string filePath = Path.Combine(folderPath, fileName);
            // 4. Create a File Stream to Save the file as data per time
            using var stream = new FileStream(filePath, FileMode.Create);
            // 5. Copy the file to file stream
            file.CopyTo(stream);
            // 6. Return File Name
            return fileName;
        }

        public static void DeleteFile(string fileName, string folderName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Files", folderName, fileName);

            if (File.Exists(fileName))
                File.Delete(filePath);
        }
    }
}
