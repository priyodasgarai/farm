namespace Farm.Interfaces
{
    public interface IFileService
    {
        public Tuple<int, string> SaveImage(IFormFile imageFile);
        public void DeleteImage(string imageFileName);
    }
}
