using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PizzaStore.Application.DTOs;
using PizzaStore.Application.Interfaces;

namespace PizzaStore.Controllers;

[ApiController]
[Route("pizza")]
public class PizzaController : ControllerBase
{
    private readonly IPizzaService _pizzaService;

    public PizzaController(IPizzaService pizzaService)
    {
        _pizzaService = pizzaService;
    }

    [HttpGet("/pizzas")]
    public async Task<IActionResult> GetAll()
    {
        var pizzas = await _pizzaService.GetAllAsync();
        return Ok(pizzas);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var pizza = await _pizzaService.GetByIdAsync(id);
        return pizza is not null ? Ok(pizza) : NotFound();
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(CreatePizzaDto dto)
    {
        var created = await _pizzaService.CreateAsync(dto);
        return Created($"/pizza/{created.Id}", created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, UpdatePizzaDto dto)
    {
        var updated = await _pizzaService.UpdateAsync(id, dto);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pizzaService.DeleteAsync(id);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{pizzaId:int}/toppings")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddTopping(int pizzaId, CreateToppingDto dto)
    {
        var topping = await _pizzaService.AddToppingAsync(pizzaId, dto);
        return topping is not null
            ? Created($"/pizza/{pizzaId}", topping)
            : NotFound(new { error = $"Pizza with ID {pizzaId} was not found." });
    }
}