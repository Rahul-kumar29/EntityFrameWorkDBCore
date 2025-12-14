using DbOperationWithCoreApp.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DbOperationWithCoreApp.Controllers
{
    [Route("api/currencies")]
    [ApiController]
    public class CurrencyController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;

        public CurrencyController(AppDbContext appDbContext) {
            _appDbContext = appDbContext;
        }

        [HttpGet("")]
        public async Task< IActionResult> GetAllCurrencies()
        {
            //var result = _appDbContext.currencies.ToList();
            var result = await (from currencies in _appDbContext.currencies
                         select currencies).ToListAsync();

            //var result = await (from currencies in _appDbContext.currencies

            //                    select new Currency
            //                    {
            //                        Id = currencies.Id,
            //                        Title = currencies.Title,
            //                    }).ToListAsync();


            // Here if we use anonnymous object like below code then it will show only
            // mapped columns not all columns

            //var result = await (from currencies in _appDbContext.currencies

            //                    select new
            //                    {
            //                        currencyId = currencies.Id,
            //                        Name = currencies.Title,
            //                    }).ToListAsync();



            //var result = await _appDbContext.currencies.ToListAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetCurrenciesById([FromRoute] int id)
        {

            var result = await _appDbContext.currencies.FindAsync(id);
            return Ok(result);
        }

        //[HttpGet("{name}")]
        //public async Task<IActionResult> GetLanguageByName([FromRoute] string name) {
        //    //var result = await _appDbContext.currencies.Where(x=> x.Title == name).FirstOrDefaultAsync();
        //    var result = await _appDbContext.currencies.FirstOrDefaultAsync(x => x.Title == name);
        //    return Ok(result);
        
        //}

        [HttpGet("{name}")]
        public async Task<IActionResult> GetLanguageByNameAndDescription([FromRoute] string name, [FromQuery] string? description)
        {
            //var result = await _appDbContext.currencies.Where(x=> x.Title == name).FirstOrDefaultAsync();
            var result = await _appDbContext.currencies.FirstOrDefaultAsync(x => x.Title == name && string.IsNullOrEmpty(description) || x.Description == description);
            return Ok(result);

        }

        [HttpPost("random")]
        public async Task<IActionResult> GetCurrenciesById([FromBody] List<int> Ids) {
            //var result = await _appDbContext.currencies.Where(x => Ids.Contains(x.Id)).ToListAsync();

            //Now if we required only few columns data not all columns data in that case we use Select
            var result = await _appDbContext.currencies
                .Where(x => Ids.Contains(x.Id))
                .Select(x => new Currency()
                {
                    Id = x.Id,
                    Title = x.Title
                }).ToListAsync();


            return Ok(result);
        }
    }
}
