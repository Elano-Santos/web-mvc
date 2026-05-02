using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using LHPet.Models;

namespace LHPet.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        // Clientes
        Cliente cliente1 = new Cliente(1, "João", "111.111.111-11", "joao@email.com", "Rex");
        Cliente cliente2 = new Cliente(2, "Maria", "222.222.222-22", "maria@email.com", "Luna");

        // Fornecedores
        Fornecedor fornecedor1 = new Fornecedor(1, "PetFood LTDA", "00.000.000/0001-00", "contato@pet.com");
        Fornecedor fornecedor2 = new Fornecedor(2, "DogTech", "11.111.111/0001-11", "dog@tech.com");

        // Listas
        List<Cliente> listaClientes = new List<Cliente>();
        List<Fornecedor> listaFornecedores = new List<Fornecedor>();

        // Adicionando
        listaClientes.Add(cliente1);
        listaClientes.Add(cliente2);

        listaFornecedores.Add(fornecedor1);
        listaFornecedores.Add(fornecedor2);

        // Enviando pra View
        ViewBag.listaClientes = listaClientes;
        ViewBag.listaFornecedores = listaFornecedores;

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}