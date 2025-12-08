using Asp.Versioning;
using AutoMapper;
using Domain.Entities.Dictionary;
using Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using WebApi.Defaults;
using WebApi.Model.Dictionary;
using WebApi.Model.Plan;
using WebApi.MsSql;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = PolicySettings.RequireDictionary)]
    [ApiVersion(1)]
    public class DictionaryController : Controller
    {

        private readonly ILogger _logger;
        private readonly IDictionaryRepository _dictRep;
        private readonly IMapper _mapper;

        public DictionaryController(
             ILoggerFactory loggerFactory_,
            IDictionaryRepository dictRep_,
                  IMapper mapper_
            )
        {
            _logger = loggerFactory_.CreateLogger("DbLogger");
            _dictRep = dictRep_;
            _mapper = mapper_;
        }

        /// <summary>
        /// Получить формы обучения
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Не авторизован</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireFormOfEducation)]
        [Route("GetFormOfEducation")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<IFormOfEducation>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetFormOfEducation()
        {

            try
            {
                var result = _dictRep.GetFormOfEducations();

                _logger.LogInformation("Fomed");
                //_logger.LogInformation(JsonSerializer.Serialize(result));


                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        /// <summary>
        /// Получить кафедры
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Не авторизован</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireChair)]
        [Route("GetChair")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<ChairViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        public IActionResult GetChair()
        {

            try
            {
                var entities = _dictRep.GetChairs();
                var result = _mapper.Map<IEnumerable<ChairViewModel>>(entities);
                _logger.LogInformation("Chairs");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Получить факультеты
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Не авторизован</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireFaculty)]
        [Route("GetFaculty")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<FacultyViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        public IActionResult GetFaculty()
        {

            try
            {
                var entities = _dictRep.GetFaculties();
                var result = _mapper.Map<IEnumerable<FacultyViewModel>>(entities);
                _logger.LogInformation("Faculty");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Получить направления подготовки/специальности
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Не авторизован</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireSpeciality)]
        [Route("GetSpeciality")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<SpecialityViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        public IActionResult GetSpeciality()
        {

            try
            {
                var entities = _dictRep.GetSpecialities();
                var result = _mapper.Map<IEnumerable<SpecialityViewModel>>(entities);
                _logger.LogInformation("Speciality");
                return Ok(entities);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Получить специализации/профили
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Не авторизован</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireSpecialization)]
        [Route("GetSpecialization")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<SpecializationViewModel>))]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        public IActionResult GetSpecialization()
        {

            try
            {
                var entities = _dictRep.GetSpecializations();
                var result = _mapper.Map<IEnumerable<SpecializationViewModel>>(entities);
                _logger.LogInformation("Specialization");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Получить иностранные языки
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Не авторизован</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireForeignLanguage)]
        [Route("GetForeignLanguage")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<ForeignLanguageViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        public IActionResult GetForeignLanguage()
        {

            try
            {
                var entities = _dictRep.GetForeignLanguages();
                var result = _mapper.Map<IEnumerable<ForeignLanguageViewModel>>(entities);
                _logger.LogInformation("ForeignLanguage");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Получить академические группы
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Не авторизован</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireGroup)]
        [Route("GetGroup")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GroupViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        public IActionResult GetGroup()
        {

            try
            {
                var entities = _dictRep.GetGroups();
                var result = _mapper.Map<IEnumerable<GroupViewModel>>(entities);
                _logger.LogInformation("Groups");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Получить дисциплины
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Не авторизован</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireDiscipline)]
        [Route("GetDiscipline")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<DisciplineViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        public IActionResult GetDiscipline()
        {

            try
            {
                var entities = _dictRep.GetDisciplines();
                var result = _mapper.Map<IEnumerable<DisciplineViewModel>>(entities);
                _logger.LogInformation("Discipline");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Получить виды работ
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Не авторизован</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireKindOfWork)]
        [Route("GetKindOfWork")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<KindOfWorkViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        public IActionResult GetKindOfWork()
        {
            try
            {
                var entities = _dictRep.GetKindOfWorks();
                var result = _mapper.Map<IEnumerable<KindOfWorkViewModel>>(entities);
                _logger.LogInformation("KindOfWork");
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

    }
}
