namespace Lab1.Models
{
    public class Publication
    {
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int Copies { get; set; }

        public Publication(string title, decimal price, int copies)
        {
            Title = title;
            Price = price;
            Copies = copies;
        }

        public void SellCopy()
        {
            if (Copies > 0)
            {
                Copies--;
                Console.WriteLine($"Sold one copy of '{Title}'. Remaining copies: {Copies}");
            }
            else
            {
                Console.WriteLine($"No copies of '{Title}' available for sale.");
            }
        }

        public override string ToString()
        {
            return $"Publication: '{Title}' - Price: ${Price:F2}, Copies: {Copies}";
        }
    }
}