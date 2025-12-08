using Asp.Versioning;
using AutoMapper;
using Domain.Entities.Dictionary;
using Domain.Entities.Student;
using Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Text.Json;
using WebApi.Defaults;
using WebApi.Model.Student;
using WebApi.MsSql;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = PolicySettings.RequireStudent)]
    [ApiVersion(1)]
    public class StudentController : Controller
    {
        private readonly IMapper _mapper;
        private readonly IStudentRepository _studRep;
        private readonly ILogger _logger;

        public StudentController(
            ILoggerFactory loggerFactory_,
            IStudentRepository studRep_,
            IMapper mapper_
            )
        {
            _logger = loggerFactory_.CreateLogger("DbLogger");
            _studRep = studRep_;
            _mapper = mapper_;
        }

        /// <summary>
        /// Получить рейтинг студентов
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireRating)]
        [Route("GetRating")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<RaitingViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetRating([FromQuery] RatingParamsModelView model_)
        {
            try
            {
                var entities = _studRep.GetRating(model_);
                var result = _mapper.Map<IEnumerable<RaitingViewModel>>(entities);
                _logger.LogInformation("Rating");


                return Ok(result);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        /// <summary>
        /// Получить студентов
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireStudentStudent)]
        [Route("GetStudent")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<StudentViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetStudent([FromQuery] StudentParamsModelView model_)
        {

            try
            {

                var entities = _studRep.GetStudent(model_);
                var result = _mapper.Map<IEnumerable<StudentViewModel>>(entities);
                _logger.LogInformation("Student");

                return Ok(result);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        /// <summary>
        /// Получить оценки
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireStudentMark)]
        [Route("GetMarks")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<MarkViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetMarks([FromQuery] MarksParamsModelView model_)
        {

            try
            {

                var entities = _studRep.GetMarks(model_);
                var result =_mapper.Map<IEnumerable<MarkViewModel>>(entities);
                _logger.LogInformation("Marks");

                return Ok(result);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        /// <summary>
        /// Получить приказы
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireStudentOrder)]
        [Route("GetOrder")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<OrderViewModel>))]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetOrder([FromQuery] OrderParamsModelView order_)
        {

            try
            {

                var entities = _studRep.GetOrders(order_);
                var result = _mapper.Map<IEnumerable<OrderViewModel>>(entities);
                _logger.LogInformation("Orders");

                return Ok(result);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        /// <summary>
        /// Получить КР ВКР
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireStudentQualificationWork)]
        //[AllowAnonymous]
        [Route("GetKRVKR")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<QualificationWorkViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetQualificationWork()
        {

            try
            {

                var entities = _studRep.GetQualificationWorks();
                var result = _mapper.Map<IEnumerable<QualificationWorkViewModel>>(entities);
                _logger.LogInformation("QualificationWork");

                return Ok(result);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        /// <summary>
        /// Получить иностранные языки студентов
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireStudentStudFogeignLanguages)]
        [Route("GetStudentForeignLanguage")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<StudentForeignLanguageViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetStudForeignLanguage()
        {

            try
            {

                var entities = _studRep.GetForeignLanguages();
                var result = _mapper.Map<IEnumerable<StudentForeignLanguageViewModel>>(entities);
                _logger.LogInformation("StudForeignLanguage");

                return Ok(result);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }
        /// <summary>
        ///  Получить отпуска студентов
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireStudentVacations)]
        [Route("GetVacations")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<VacationViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetVacations()
        {
            try
            {

                var entities = _studRep.GetVacations();
                var result = _mapper.Map<IEnumerable<VacationViewModel>>(entities);
                _logger.LogInformation("Vacations");
                return Ok(result);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        ///  Получить льготы студентов
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireStudentBenefits)]
        [Route("GetBenefits")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<BenefitViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetBenefits()
        {
            try
            {

                var entities = _studRep.GetBenefits();
                var result = _mapper.Map<IEnumerable<BenefitViewModel>>(entities);
                _logger.LogInformation("Benefits");
                return Ok(result);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        /// <summary>
        /// Получить группы инвалидности
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireStudentDisabilityGroups)]
        [Route("GetDisabilityGroups")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<DisabilityGroupViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetDisabilityGroups()
        {
            try
            {

                var entities = _studRep.GetDisabilityGroups();
                var result = _mapper.Map<IEnumerable<DisabilityGroupViewModel>>(entities);
                _logger.LogInformation("DisabilityGroups");
                return Ok(result);
            }
            catch (Exception ex)
            {

                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        /// <summary>
        /// Получить документы об образовании
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequireStudentEducationDocuments)]
        [Route("GetEducationDocuments")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<EducationDocumentViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetEducationDocuments()
        {
            try
            {

                var entities = _studRep.GetEducationDocuments();
                var result = _mapper.Map<IEnumerable<EducationDocumentViewModel>>(entities);
                _logger.LogInformation("EducationDocuments");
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
