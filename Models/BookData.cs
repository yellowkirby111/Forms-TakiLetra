using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Forms_TakiLetra.Models
{
    public class BookData
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public string ISBN { get; set; }
        public string Description { get; set; }

        // Adicione estas novas propriedades:
        public string Id { get; set; }
        public string Type { get; set; }
        public string Format { get; set; }
        public string Duration { get; set; }
        public string Narrator { get; set; }

        private static readonly string FilePath = Path.Combine(Application.StartupPath, "Books.txt");

        // Adicione este método estático:
        public static string GenerateId()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
        }

        public static List<BookData> LoadBooks()
        {
            if (!File.Exists(FilePath))
            {
                // Criar dados de exemplo se o arquivo não existir
                CreateSampleData();
            }

            var books = new List<BookData>();
            var lines = File.ReadAllLines(FilePath);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(':');
                if (parts.Length >= 5) // Mínimo de campos necessários
                {
                    // Usar declarações explícitas para compatibilidade C# 7.3
                    int stock;
                    decimal price;
                    
                    books.Add(new BookData
                    {
                        Title = parts.Length > 0 ? parts[0] : string.Empty,
                        Author = parts.Length > 1 ? parts[1] : string.Empty,
                        Category = parts.Length > 2 ? parts[2] : string.Empty,
                        Stock = parts.Length > 3 && int.TryParse(parts[3], out stock) ? stock : 0,
                        Price = parts.Length > 4 && decimal.TryParse(parts[4], out price) ? price : 0m,
                        ISBN = parts.Length > 5 ? parts[5] : string.Empty,
                        Description = parts.Length > 6 ? parts[6] : string.Empty,
                        Id = parts.Length > 7 ? parts[7] : GenerateId(),
                        Type = parts.Length > 8 ? parts[8] : "Book",
                        Format = parts.Length > 9 ? parts[9] : string.Empty,
                        Duration = parts.Length > 10 ? parts[10] : string.Empty,
                        Narrator = parts.Length > 11 ? parts[11] : string.Empty
                    });
                }
            }
            return books;
        }

        private static void CreateSampleData()
        {
            var sampleBooks = new List<BookData>
            {
                new BookData 
                { 
                    Title = "O Pequeno Príncipe", 
                    Author = "Antoine de Saint-Exupéry", 
                    Category = "Literatura", 
                    Stock = 15, 
                    Price = 12.50m, 
                    ISBN = "978-9722040563", 
                    Description = "Uma fábula poética sobre amizade e amor",
                    Id = GenerateId(),
                    Type = "Book"
                },
                new BookData 
                { 
                    Title = "Os Lusíadas", 
                    Author = "Luís de Camões", 
                    Category = "História", 
                    Stock = 8, 
                    Price = 18.90m, 
                    ISBN = "978-9722040570", 
                    Description = "Epopeia portuguesa que celebra os feitos dos navegadores",
                    Id = GenerateId(),
                    Type = "Book"
                },
                new BookData 
                { 
                    Title = "Harry Potter e a Pedra Filosofal", 
                    Author = "J.K. Rowling", 
                    Category = "Fantasia", 
                    Stock = 25, 
                    Price = 15.99m, 
                    ISBN = "978-9722040587", 
                    Description = "A história de um jovem bruxo e suas aventuras",
                    Id = GenerateId(),
                    Type = "Book"
                },
                new BookData 
                { 
                    Title = "Dom Casmurro", 
                    Author = "Machado de Assis", 
                    Category = "Literatura", 
                    Stock = 12, 
                    Price = 14.50m, 
                    ISBN = "978-9722040594", 
                    Description = "Romance sobre ciúme e desconfiança",
                    Id = GenerateId(),
                    Type = "EBook",
                    Format = "PDF/EPUB"
                },
                new BookData 
                { 
                    Title = "1984", 
                    Author = "George Orwell", 
                    Category = "Ficção", 
                    Stock = 20, 
                    Price = 16.80m, 
                    ISBN = "978-9722040600", 
                    Description = "Distopia sobre vigilância e controle totalitário",
                    Id = GenerateId(),
                    Type = "AudioBook",
                    Format = "MP3",
                    Duration = "11h 22min",
                    Narrator = "João Silva"
                },
                new BookData 
                { 
                    Title = "O Código Da Vinci", 
                    Author = "Dan Brown", 
                    Category = "Mistério", 
                    Stock = 18, 
                    Price = 19.90m, 
                    ISBN = "978-9722040617", 
                    Description = "Thriller sobre símbolos e mistérios religiosos",
                    Id = GenerateId(),
                    Type = "Book"
                },
                new BookData 
                { 
                    Title = "Sapiens", 
                    Author = "Yuval Noah Harari", 
                    Category = "História", 
                    Stock = 10, 
                    Price = 22.50m, 
                    ISBN = "978-9722040624", 
                    Description = "Uma breve história da humanidade",
                    Id = GenerateId(),
                    Type = "EBook",
                    Format = "PDF/EPUB"
                },
                new BookData 
                { 
                    Title = "A Menina que Roubava Livros", 
                    Author = "Markus Zusak", 
                    Category = "Romance", 
                    Stock = 14, 
                    Price = 17.20m, 
                    ISBN = "978-9722040631", 
                    Description = "História comovente sobre o poder dos livros",
                    Id = GenerateId(),
                    Type = "AudioBook",
                    Format = "MP3",
                    Duration = "13h 56min",
                    Narrator = "Maria Santos"
                }
            };

            SaveBooks(sampleBooks);
        }

        public static void SaveBooks(List<BookData> books)
        {
            var lines = books.Select(b => $"{b.Title}:{b.Author}:{b.Category}:{b.Stock}:{b.Price}:{b.ISBN}:{b.Description}:{b.Id}:{b.Type}:{b.Format}:{b.Duration}:{b.Narrator}");
            File.WriteAllLines(FilePath, lines);
        }

        public static List<BookData> SearchBooks(string searchTerm)
        {
            var books = LoadBooks();
            if (string.IsNullOrWhiteSpace(searchTerm))
                return books;

            return books.Where(b => 
                (b.Title ?? string.Empty).IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (b.Author ?? string.Empty).IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (b.Category ?? string.Empty).IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                (b.ISBN ?? string.Empty).IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0
            ).ToList();
        }

        public static List<BookData> GetBooksByCategory(string category)
        {
            var books = LoadBooks();
            if (string.IsNullOrWhiteSpace(category))
                return books;

            return books.Where(b => string.Equals(b.Category, category, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public static List<BookData> GetBooksSubset(int startIndex, int count)
        {
            var books = LoadBooks();
            
            if (startIndex < 0) startIndex = 0;
            if (startIndex >= books.Count) return new List<BookData>();
            
            if (count <= 0) return new List<BookData>();
            if (startIndex + count > books.Count) count = books.Count - startIndex;
            
            return books.Skip(startIndex).Take(count).ToList();
        }

        public bool IsAvailable => Stock > 0;

        public override string ToString()
        {
            return $"{Title} - {Author} ({Category}) - Stock: {Stock}";
        }
    }
}