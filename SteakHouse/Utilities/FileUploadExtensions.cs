namespace SteakHouse.Utilities
{
    public static class FileUploadExtensions
    {
        public static string SaveImage(this IFormFile ImageFile,IWebHostEnvironment env,string folder)
        {
            string path = Path.Combine(env.WebRootPath, folder);
            string fileName=Guid.NewGuid().ToString()+ImageFile.FileName;
            string fullPath=Path.Combine(path,fileName);
            if(!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            using(FileStream stream=new FileStream(fullPath,FileMode.Create))
            {
                ImageFile.CopyTo(stream);
            }
            return fileName;
        }
    }
}
