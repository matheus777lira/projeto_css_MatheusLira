using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using projeto_css_MatheusLira.Models;

namespace projeto_css_MatheusLira.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Car_Cadastro()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Car_cadastrar(string modelo, string marca, int ano, double preco)
        {
            if (string.IsNullOrEmpty(modelo) || string.IsNullOrEmpty(marca))
            {
                ViewData["Message"] = "Os parametros não podem estar vazios.";
                return View();
            }

            string connectionString = "Server=localhost; Database=cad_car;Uid=root;Pwd=123456;";
            string query = "INSERT INTO car_log (modelo, marca,ano,preco) VALUES (@modelo, @marca,@ano,@preco);";

            try
            {
                using var connection = new MySqlConnection(connectionString);
                using var command = new MySqlCommand(query, connection);
                {
                    command.Parameters.AddWithValue("@modelo", modelo);
                    command.Parameters.AddWithValue("@marca", marca);
                    command.Parameters.AddWithValue("@ano", ano);
                    command.Parameters.AddWithValue("@preco", preco);

                    connection.Open();
                    int linhasAfetadas = command.ExecuteNonQuery();

                    ViewData["Message"] = linhasAfetadas > 0
                        ? "Carro cadastrado com sucesso!"
                        : "Ocorreu um erro e o seu  carro nao foi cadastrado";
                }
            }
            catch (MySqlException ex)
            {
                ViewData["Message"] = $"ERRO de banco de dados: {ex.Message}";
            }
            return View();

        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}