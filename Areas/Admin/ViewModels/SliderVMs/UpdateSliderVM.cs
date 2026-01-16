namespace WebAppPractiece.Areas.Admin.ViewModels.SliderVMs
{
    public class UpdateSliderVM
    {
        public int Id { get; set; }
        public string? ExistingImage { get; set; }
        public IFormFile? Photo { get; set; }
    }
}
