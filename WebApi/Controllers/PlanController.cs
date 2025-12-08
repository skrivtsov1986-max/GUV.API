using Asp.Versioning;
using AutoMapper;
using Domain.Entities.Dictionary;
using Domain.Entities.Plan;
using Domain.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Defaults;
using WebApi.Model.Plan;
using WebApi.Model.Student;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Policy = PolicySettings.RequirePlan)]
    public class PlanController : Controller
    {
        private readonly ILogger _logger;
        private readonly IPlanRepository _planRep;
        private readonly IMapper _mapper;

        public PlanController(
             ILoggerFactory loggerFactory_,
            IPlanRepository planRep_,
             IMapper mapper_
            )
        {
            _logger = loggerFactory_.CreateLogger("DbLogger");
            _planRep = planRep_;
            _mapper = mapper_;
        }


        /// <summary>
        /// Рабочий учебный план (РУП)
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequirePlanWorkingCurriculum)]
        [Route("GetWorkingCurriculum")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<WorkingCurriculumViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetWorkingCurriculum()
        {
            try
            {
                var entities = _planRep.GetWorkingCurriculums();
                var result = _mapper.Map<IEnumerable<WorkingCurriculumViewModel>>(entities);

                _logger.LogInformation("WorkingCurriculum");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }
        /// <summary>
        /// Базовый учебный план (БУП)
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequirePlanCoreCurriculum)]
        [Route("GetCoreCurriculum")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<CoreCurriculumViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetCoreCurriculum()
        {
            try
            {
                var entities = _planRep.GetCoreCurriculums();
                var result = _mapper.Map<IEnumerable<CoreCurriculumViewModel>>(entities);

                _logger.LogInformation("CoreCurriculum");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }


        /// <summary>
        /// Дисциплины БУПа
        /// </summary>
        /// <param name="params_">ссылка на БУП</param>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequirePlanDisciplineOfCore)]
        [Route("GetDisciplineCore")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<DisciplineOfCoreCurriculumViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetDisciplineOfCoreCurriculum(
            [FromQuery] DisciplineOfCoreCurriculumParamsViewModel params_)
        {
            try
            {
                var entities = _planRep.GetDisciplineOfCoreCurriculums(params_);
                var result = _mapper.Map<IEnumerable<DisciplineOfCoreCurriculumViewModel>>(entities);

                _logger.LogInformation($"DisciplineOfCoreCurriculum: CoreCurriculumId={params_.CoreCurriculumId}");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }
        
        /// <summary>
        /// Группы БУПа
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequirePlanGroupCore)]
        [Route("GetGroupsOfCoreCurriculum")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<GroupOfCoreCurriculumViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetGroupsOfCoreCurriculum()
        {
            try
            {
                var entities = _planRep.GetGroupsOfCoreCurriculum();
                var result = _mapper.Map<IEnumerable<GroupOfCoreCurriculumViewModel>>(entities);

                _logger.LogInformation("GroupsOfCoreCurriculum");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        /// <summary>
        /// Компетенции БУПа
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequirePlanCompetenceOfCore)]
        [Route("GetCompetencesOfCoreCurriculum")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<CompetenceOfCoreCurriculumViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetCompetencesOfCoreCurriculum()
        {
            try
            {
                var entities = _planRep.GetCompetencesOfCoreCurriculum();
                var result = _mapper.Map<IEnumerable<CompetenceOfCoreCurriculumViewModel>>(entities);

                _logger.LogInformation("CompetencesOfCoreCurriculum");

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }

        }

        /// <summary>
        /// Семестры БУПа
        /// </summary>
        /// <returns></returns>
        /// <response code="200">Успех</response>
        /// <response code="401">Требуется авторизация</response>
        /// <response code="404">Endpoint не найден</response>
        /// <response code="500">Внутренняя ошибка</response>
        [HttpGet]
        [Authorize(Policy = PolicySettings.RequirePlanSemesterOfCore)]
        [Route("GetSemestersOfCoreCurriculum")]
        [ProducesResponseType(200, Type = typeof(IEnumerable<SemesterOfCoreCurriculumViewModel>))]
        [ProducesResponseType(401, Type = null)]
        [ProducesResponseType(404, Type = null)]
        [ProducesResponseType(500, Type = null)]
        [Produces("application/json")]
        [ApiVersion(1)]
        public IActionResult GetSemestersOfCoreCurriculum()
        {
            try
            {
                var entities = _planRep.GetSemesterOfCoreCurriculums();
                var result = _mapper.Map<IEnumerable<SemesterOfCoreCurriculumViewModel>>(entities);

                _logger.LogInformation("SemesterOfCoreCurriculum");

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
