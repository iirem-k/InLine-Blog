namespace BlogV1.Models.ViewModels
{
    public class DashboardViewModel
    {
        //Toplam blog sayısı
        public int TotalBlogCount { get; set; }
        //Toplam görüntülenme sayısı 
        public int TotalViewCount { get; set; }
        // en çok götüntülenen blog
        public Blog MostviewedCount { get; set; }
        // son yayınlanan blog
        public Blog LatesBlog { get; set; }
        //toplam yorum sayısı
        public int TotalCommentCount { get; set; }
        public Blog MostCommentedBlog { get; set; }
    }
}
