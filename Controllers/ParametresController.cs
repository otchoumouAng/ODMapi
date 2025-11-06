using Microsoft.AspNetCore.Mvc;
using odm_api.Models;
using odm_api.Repositories;

namespace odm_api.Controllers
{
    [ApiController]
    [Route("api/parametre")]         
    public class ParametreController : ControllerBase   
    {
        private readonly ParametreRepository _repository;

        public ParametreController(ParametreRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<List<Parametre>> GetAll()
        {
            var parametres = _repository.GetAllParametres();
            return Ok(parametres);
        }
    }
}