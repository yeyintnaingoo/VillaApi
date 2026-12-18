using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VillaApi.Data;
using VillaApi.Models;
using VillaApi.Models.DTO;
using VillaApi.Models.DTO.VillaAmenities;

namespace VillaApi.Controllers
{
    [Route("api/villa-amenities")]
    [ApiController]
    public class VillaAmenitiesController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        private readonly IMapper _mapper;

        public VillaAmenitiesController(ApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        [HttpGet]
        [Route("get-villa-amenities")]
        public async Task<ActionResult<ApiResponse<IEnumerable<Models.DTO.VillaAmenities.VillaAmenitiesDTO>>>> GetVillaAminities()
        {

            var villaAmenities = await _db.VillaAmenities.ToListAsync();
            var dtoResponse = _mapper.Map<List<Models.DTO.VillaAmenities.VillaAmenitiesDTO>>(villaAmenities);
            var response = ApiResponse<IEnumerable<Models.DTO.VillaAmenities.VillaAmenitiesDTO>>.Ok(dtoResponse, "Villa Aminities retrieved successfully");
            return Ok(response);


        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<IEnumerable<Models.DTO.VillaAmenities.VillaAmenitiesDTO>>>> GetVillaAminitiesById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa Aminities with ID greater than 0"));
                }
                var villaAminities = await _db.VillaAmenities.FirstOrDefaultAsync(v => v.Id == id);
                if (villaAminities == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa Aminities with ID {id} not found"));
                }
                return base.Ok(ApiResponse<Models.DTO.VillaAmenities.VillaAmenitiesDTO>.Ok(_mapper.Map<Models.DTO.VillaAmenities.VillaAmenitiesDTO>(villaAminities), $"Vill Aminities with ID {id} retrieved successfully"));
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal Server Error. Error occur while creating {e.Message}");
            }


        }

        [HttpPost()]
        public async Task<ActionResult<ApiResponse<Models.DTO.VillaAmenities.VillaAmenitiesDTO>>> CreateVillaAmenities(VillaAmenitiesCreateDTO villaAmDTO)
        {
            try
            {
                if (villaAmDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa Aminities is null"));
                }
                var duplicate = await _db.VillaAmenities.FirstOrDefaultAsync(v => v.Name.ToLower() == villaAmDTO.Name);
                if (duplicate != null)
                {
                    return Conflict(ApiResponse<object>.Conflict($"Villa with {villaAmDTO.Name} already exits"));
                }
                VillaAmenities villaAmenities = _mapper.Map<VillaAmenities>(villaAmDTO);

                await _db.AddAsync(villaAmenities);
                await _db.SaveChangesAsync();
                var response = ApiResponse<Models.DTO.VillaAmenities.VillaAmenitiesDTO>.CreatedAt(_mapper.Map<Models.DTO.VillaAmenities.VillaAmenitiesDTO>(villaAmenities), $"Villa with ID {villaAmenities.Id} created successfully");

                return CreatedAtAction(nameof(GetVillaAminitiesById), new { id = villaAmenities.Id }, response);

            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal Server Error. Error occur while creating {e.Message}");
            }
        }

        [HttpDelete()]
        public async Task<ActionResult> DeleteVillaAmenities(int id)
        {
            try
            {

                var villaExist = await _db.Villa.FirstOrDefaultAsync(v => v.Id == id);
                if (villaExist == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa with ID {id} not found"));
                }
                _db.Villa.Remove(villaExist);

                await _db.SaveChangesAsync();

                var response = ApiResponse<object>.NoContent($"Villa with ID {id} deleted successfully");
                return Ok(response);
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal Server Error.Error occor while updating {e.Message}");
            }
        }

        [HttpPatch("{id:int}")]
        public async Task<ActionResult<ApiResponse<VillaAmenitiesUpdateDTO>>> UpdateVilla(int id,VillaAmenitiesUpdateDTO villaAmenitiesDTO)
        {
            try
            {
                if (villaAmenitiesDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa Amenities object is null"));

                }
                if (id != villaAmenitiesDTO.Id)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Villa Amenities ID mismatch"));

                }
                var villaExist = await _db.VillaAmenities.FirstOrDefaultAsync(v => v.Id == id);
                if (villaExist == null)
                {
                    return NotFound(ApiResponse<object>.NotFound($"Villa with ID {id} not found"));
                }
                var duplicate = await _db.VillaAmenities.FirstOrDefaultAsync(v => v.Name.ToLower() == villaAmenitiesDTO.Name.ToLower() && v.Id != villaAmenitiesDTO.Id);

                if (duplicate != null)
                {
                    return Conflict(ApiResponse<object>.Conflict($"Villa Amenities with {villaAmenitiesDTO.Name} already exits"));
                }
                _mapper.Map(villaAmenitiesDTO, villaExist);
                villaExist.UpdatedDate = DateTime.UtcNow;

                await _db.SaveChangesAsync();

                return base.Ok(ApiResponse<VillaAmenitiesUpdateDTO>.Ok(villaAmenitiesDTO, $"Villa Amenities with ID {id} updated successfully"));
            }
            catch (Exception e)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal Server Error.Error occor while updating {e.Message}");
            }
        }




    }
}
