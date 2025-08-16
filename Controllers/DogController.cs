using Microsoft.AspNetCore.Mvc;
using DogPack.Models;

namespace DogPack.Controllers
{
    public class DogController : Controller
    {
        public IActionResult Index()
        {
            // Lista de razas
            var breeds = new[]
            {
                "Labrador Retriever", "Poodle", "Pastor Alemán", "Bulldog Francés", "Golden Retriever",
                "Beagle", "Rottweiler", "Yorkshire Terrier", "Dachshund", "Boxer",
                "Shih Tzu", "Siberian Husky", "Chihuahua", "Doberman", "Border Collie",
                "Pug", "Cocker Spaniel", "Malamute de Alaska", "Akita Inu", "Samoyedo"
            };

            // Diccionario de razas con imágenes (usar imágenes directas, no enlaces de Pinterest con redirecciones)
            var breedImages = new Dictionary<string, string>
            {
                { "Labrador Retriever", "https://i.pinimg.com/736x/31/b5/c4/31b5c4024bebaadf882e60e2ed0e5605.jpg" },
                { "Poodle", "https://us.123rf.com/450wm/kaiskynet/kaiskynet1605/kaiskynet160500187/56547643-puddle-dog-posing-isolated-on-white-background.jpg" },
                { "Pastor Alemán", "https://i.pinimg.com/736x/ff/58/d2/ff58d213ab83647605b166a44b1dc34f.jpg" },
                { "Bulldog Francés", "https://i.pinimg.com/736x/6d/3f/61/6d3f61182c4b6d64b2d0b11acb46d37d.jpg" },
                { "Golden Retriever", "https://i.pinimg.com/736x/f1/cc/2b/f1cc2b8bc56d5c9a9e485cf5b2fc6f12.jpg" },
                { "Beagle", "https://i.pinimg.com/736x/b0/3a/62/b03a627a3bfb58bba9e47f620e0ff0d3.jpg" },
                { "Rottweiler", "https://i.pinimg.com/736x/02/3b/d8/023bd80212c77f342a2963d7b39c571e.jpg" },
                { "Yorkshire Terrier", "https://i.pinimg.com/736x/2e/5a/2a/2e5a2a3f2a48d88a7963179c9181e4a0.jpg" },
                { "Dachshund", "https://i.pinimg.com/736x/77/fd/2b/77fd2b29e02f8bc2187358b9c3e42354.jpg" },
                { "Boxer", "https://i.pinimg.com/736x/06/38/9f/06389f5e13aa2ff5a9d8b77c9e508d80.jpg" },
                { "Shih Tzu", "https://i.pinimg.com/736x/cc/41/22/cc4122cfdcf89424a6d8e19cf5f6f45f.jpg" },
                { "Siberian Husky", "https://i.pinimg.com/736x/f5/40/38/f540384d6cc6d9d1e1d5e4bb9674b8bb.jpg" },
                { "Chihuahua", "https://i.pinimg.com/736x/21/6a/cf/216acf7c3d2734a4cb4c9178812f5867.jpg" },
                { "Doberman", "https://i.pinimg.com/736x/a7/83/cd/a783cde8a3d08c52b99b59c7f42ab3d8.jpg" },
                { "Border Collie", "https://i.pinimg.com/736x/d7/58/d5/d758d56a9f5d52d7e3f08a7b05e4d727.jpg" },
                { "Pug", "https://i.pinimg.com/736x/ed/1c/d1/ed1cd13f9d2a7c35bcdb77fd8d6dd579.jpg" },
                { "Cocker Spaniel", "https://i.pinimg.com/736x/0e/b7/8a/0eb78a6307fcacb780f0561cf6e8d0f3.jpg" },
                { "Malamute de Alaska", "https://i.pinimg.com/736x/16/28/c3/1628c39e71ffb9bceea32f8d41d1f85a.jpg" },
                { "Akita Inu", "https://i.pinimg.com/736x/3c/b7/ee/3cb7ee16d4d8d0de53880c6c52410e7b.jpg" },
                { "Samoyedo", "https://i.pinimg.com/736x/31/b5/c4/31b5c4024bebaadf882e60e2ed0e5605.jpg" }
            };

            var dogs = new List<DogBreed>();

            // Generar lista de 100 perros
            for (int i = 0; i < 100; i++)
            {
                var breed = breeds[i % breeds.Length];
                dogs.Add(new DogBreed
                {
                    Id = i + 1,
                    Nombre = breed,
                    Descripcion = $"Descripción de la raza {breed}",
                    ImagenUrl = breedImages.ContainsKey(breed) ? breedImages[breed] : "https://via.placeholder.com/800x600?text=Sin+Imagen",
                    Categoria = (i % 3 == 0) ? "Grande" : (i % 2 == 0) ? "Mediano" : "Pequeño"
                });
            }

            return View(dogs);
        }
    }
}
    