using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Linq;
using System.IO;
using System.Collections.Generic;

namespace BurmaProjectApi.BpiSample.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZodiacController : ControllerBase
    {
        
        private static ZodiacResponse? _zodiacData;

        public ZodiacController()
        {
            
            if (_zodiacData == null)
            {
                string fileName = "Zodiac.json";
              
                    string json = System.IO.File.ReadAllText(fileName);
                    _zodiacData = JsonConvert.DeserializeObject<ZodiacResponse>(json);
                
            }
        }

        [HttpGet("Signs")]
        public IActionResult GetZodiacSignSummaries()
        {
            if (_zodiacData == null || _zodiacData.ZodiacSignsDetail == null)
            {
                return NotFound("Zodiac data could not be loaded.");
            }

          
            var zodiacSummaries = _zodiacData.ZodiacSignsDetail.Select(x => new ZodiacSignSummary
            {
                Id = x.Id,
                Name = x.Name,
                MyanmarMonth = x.MyanmarMonth,
                Dates = x.Dates
            }).ToList();

            return Ok(zodiacSummaries);
        }

        
        [HttpGet("{id:int}")]
        public IActionResult GetZodiacSignById(int id)
        {
            if (_zodiacData == null || _zodiacData.ZodiacSignsDetail == null)
            {
                return NotFound("Zodiac data could not be loaded.");
            }

            
            
            var sign = _zodiacData.ZodiacSignsDetail.FirstOrDefault(x => x.Id == id);

            if (sign == null)
            {
                
                return NotFound($"Zodiac sign with ID {id} not found.");
            }

            return Ok(sign);
        }
    }

    
    public class ZodiacSignSummary
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MyanmarMonth { get; set; }

        public string Dates { get; set; }
    }


    
    public class ZodiacResponse
    {
        public List<ZodiacDetail> ZodiacSignsDetail { get; set; }
    }

    public class ZodiacDetail
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string MyanmarMonth { get; set; }
        public string ZodiacSignImageUrl { get; set; }
        public string ZodiacSign2ImageUrl { get; set; }
        public string Dates { get; set; }
        public string Element { get; set; }
        public string ElementImageUrl { get; set; }
        public string LifePurpose { get; set; }
        public string Loyal { get; set; }
        public string RepresentativeFlower { get; set; }
        public string Angry { get; set; }
        public string Character { get; set; }
        public string PrettyFeatures { get; set; }
        public List<Trait> Traits { get; set; }
    }

    public class Trait
    {
        
      
        public string Name { get; set; }

       
        public int Percentage { get; set; }
    }
}