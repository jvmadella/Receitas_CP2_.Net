using Microsoft.AspNetCore.Mvc;
using ReceitasMVC.Models;

namespace ReceitasMVC.Controllers
{
    public class ReceitasController : Controller
    {
        private static List<Receita> receitas = new List<Receita>
        {
            // Doce
            new Receita { Id = 1, Nome = "Brigadeiro", Categoria = CategoriaReceita.Doce,
                Ingredientes = "Leite condensado, chocolate em pó, manteiga, granulado",
                ModoPreparo = "Cozinhar leite condensado, chocolate e manteiga até soltar do fundo. Enrolar e passar no granulado.",
                DataCriacao = DateTime.Now.AddDays(-10)
            },
            new Receita { Id = 2, Nome = "Pudim de Leite", Categoria = CategoriaReceita.Doce,
                Ingredientes = "Leite, ovos, leite condensado, açúcar",
                ModoPreparo = "Misturar e assar em banho-maria. Desenformar quando frio.",
                DataCriacao = DateTime.Now
            },
            // Salgada
            new Receita { Id = 3, Nome = "Panqueca de Carne", Categoria = CategoriaReceita.Salgada,
                Ingredientes = "Farinha, leite, ovo, carne moída, cebola, temperos",
                ModoPreparo = "Fazer massa, fritar panquecas e rechear com carne refogada.",
                DataCriacao = DateTime.Now.AddDays(-5)
            },
            new Receita { Id = 4, Nome = "Omelete Simples", Categoria = CategoriaReceita.Salgada,
                Ingredientes = "Ovos, sal, pimenta, queijo (opcional)",
                ModoPreparo = "Bater ovos e fritar em frigideira. Adicionar recheio se desejar.",
                DataCriacao = DateTime.Now.AddDays(-4)
            },
            // Fitness
            new Receita { Id = 5, Nome = "Smoothie Proteico", Categoria = CategoriaReceita.Fitness,
                Ingredientes = "Banana, leite vegetal, whey protein, aveia",
                ModoPreparo = "Bater todos os ingredientes no liquidificador até ficar homogêneo.",
                DataCriacao = DateTime.Now.AddDays(-3)
            },
            new Receita { Id = 6, Nome = "Salada de Quinoa", Categoria = CategoriaReceita.Fitness,
                Ingredientes = "Quinoa, tomate, pepino, cebola, azeite, limão",
                ModoPreparo = "Cozinhar quinoa e misturar com os demais ingredientes.",
                DataCriacao = DateTime.Now.AddDays(-2)
            },
            // Vegana
            new Receita { Id = 7, Nome = "Hambúrguer de Grão-de-Bico", Categoria = CategoriaReceita.Vegana,
                Ingredientes = "Grão-de-bico, cebola, alho, farinha de aveia, temperos",
                ModoPreparo = "Processar ingredientes, formar hambúrgueres e grelhar.",
                DataCriacao = DateTime.Now.AddDays(-7)
            },
            new Receita { Id = 8, Nome = "Curry de Legumes", Categoria = CategoriaReceita.Vegana,
                Ingredientes = "Legumes variados, leite de coco, curry, cebola, alho",
                ModoPreparo = "Refogar temperos e cozinhar os legumes com leite de coco e curry.",
                DataCriacao = DateTime.Now.AddDays(-6)
            },
            // Bebidas
            new Receita { Id = 9, Nome = "Suco Verde", Categoria = CategoriaReceita.Bebidas,
                Ingredientes = "Couve, maçã, limão, água",
                ModoPreparo = "Bater tudo no liquidificador e coar se desejar.",
                DataCriacao = DateTime.Now.AddDays(-1)
            },
            new Receita { Id = 10, Nome = "Chá Gelado de Hortelã", Categoria = CategoriaReceita.Bebidas,
                Ingredientes = "Hortelã, água, açúcar ou adoçante, gelo",
                ModoPreparo = "Preparar chá de hortelã, gelar e servir com gelo.",
                DataCriacao = DateTime.Now
            }
        };

        private static int proximoId = receitas.Max(r => r.Id) + 1;

        public IActionResult Index(string? busca)
        {
            var lista = string.IsNullOrEmpty(busca)
                ? receitas.OrderByDescending(r => r.DataCriacao).ToList()
                : receitas.Where(r => r.Nome.Contains(busca, StringComparison.OrdinalIgnoreCase)).OrderByDescending(r => r.DataCriacao).ToList();

            return View(lista);
        }

        public IActionResult Create()
        {
            ViewData["Action"] = "Create";
            return View("Form", new Receita());
        }

        [HttpPost]
        public IActionResult Create(Receita receita)
        {
            receita.Id = proximoId++;
            receita.DataCriacao = DateTime.Now;
            receitas.Add(receita);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var receita = receitas.FirstOrDefault(r => r.Id == id);
            if (receita == null) return NotFound();
            ViewData["Action"] = "Edit";
            return View("Form", receita);
        }

        [HttpPost]
        public IActionResult Edit(Receita receita)
        {
            var original = receitas.FirstOrDefault(r => r.Id == receita.Id);
            if (original != null)
            {
                original.Nome = receita.Nome;
                original.Ingredientes = receita.Ingredientes;
                original.ModoPreparo = receita.ModoPreparo;
                original.Categoria = receita.Categoria;
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var receita = receitas.FirstOrDefault(r => r.Id == id);
            if (receita == null) return NotFound();
            return View(receita);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmado(int id)
        {
            var receita = receitas.FirstOrDefault(r => r.Id == id);
            if (receita != null)
                receitas.Remove(receita);

            return RedirectToAction(nameof(Index));
        }
    }
}
