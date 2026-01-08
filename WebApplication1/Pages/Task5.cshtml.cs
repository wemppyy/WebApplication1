using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication1.Pages
{
    public class Cytata
    {
        public string AuthorImageUrl { get; set; }
        public string Author { get; set; }
        public string Text { get; set; }

        public Cytata(string authorImageUrl, string author, string text)
        {
            AuthorImageUrl = authorImageUrl;
            Author = author;
            Text = text;
        }
    }
    public class Task5Model : PageModel
    {
        public List<Cytata> Cytaty { get; private set; } = new List<Cytata>();
        public int RandomNumber { get; private set; }

        public void OnGet()
        {
            Cytaty.Add(new Cytata("/assets/oskar.png", "Оскар Уайльд «Портрет Доріана Грея»", "Ми не виносимо людей з тими ж недоліками, що і у нас."));
            Cytaty.Add(new Cytata("/assets/mark.png", "Марк Твен", "Двадцять років потому ви будете більше розчаровані тим, чого не зробили, ніж тим, що зробили."));
            Cytaty.Add(new Cytata("/assets/henry.png", "Генрі Форд", "Якщо ви думаєте, що зможете – ви праві. Якщо думаєте, що не зможете – теж праві."));
            Cytaty.Add(new Cytata("/assets/steve.png", "Стів Джобс", "Ваш час обмежений, тож не витрачайте його, живучи чужим життям."));
            Cytaty.Add(new Cytata("/assets/elon.png", "Ілон Маск", "Коли щось досить важливе, ти робиш це, навіть якщо шанси не на твоєму боці."));

            RandomNumber = new Random().Next(0, Cytaty.Count);
        }
    }
}
