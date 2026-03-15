using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using restapi_test.Context;
using restapi_test.Models;
using restapi_test.Services;

namespace restapi_test.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly OrdersDbContext _db;
        private readonly CatalogService _catalog;

        public OrdersController(OrdersDbContext db, CatalogService catalog)
        {
            _db = db;
            _catalog = catalog;
        }

        // GET /api/orders — Lister toutes les commandes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _db.Orders.ToListAsync();
            return Ok(orders);
        }

        // GET /api/orders/{id} — Obtenir une commande par ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _db.Orders.FindAsync(id);
            if (order == null)
                return NotFound("Commande introuvable.");
            return Ok(order);
        }

        // POST /api/orders — Créer une commande
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
        {
            // 1. Appel au Service Catalogue
            ProductDto? product;
            try
            {
                product = await _catalog.GetProductById(dto.ProductId);
            }
            catch (Exception)
            {
                return StatusCode(503, "Service catalogue indisponible.");
            }

            // 2. Vérifier l'existence du produit → 404
            if (product == null)
                return NotFound("Produit inexistant.");

            // 3. Vérifier le stock suffisant → 400
            if (product.Stock < dto.Quantity)
                return BadRequest("Stock insuffisant.");

            // 4. Calculer le prix total et créer la commande
            var order = new Order
            {
                ProductId = dto.ProductId,
                ProductName = product.Name,
                Quantity = dto.Quantity,
                UnitPrice = product.Price,
                TotalPrice = dto.Quantity * product.Price,
                OrderDate = DateTime.Now
            };

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();

            // 5. Mettre à jour le stock dans le catalogue
            await _catalog.UpdateStock(dto.ProductId, product.Stock - dto.Quantity);

            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }
    }
}
