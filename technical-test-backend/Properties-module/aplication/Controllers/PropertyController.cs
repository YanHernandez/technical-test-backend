using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Module.Properties;
using technical_test_backend.Common;

namespace technical_test_backend.Controllers;

[ApiController]
[Route("[controller]")]
public class PropertyController : ControllerBase
{
    private readonly PropertySaveUseCase _propertySaveUseCase;
    private readonly PropertyGetUseCase _propertyGetUseCase;
    private readonly PropertyGetAllUseCase _propertyGetAllUseCase;
    private readonly PropertyUpdateUseCase _propertyUpdateUseCase;
    private readonly PropertyDeleteUseCase _propertyDeleteUseCase;
    private readonly IResponseService _responseService;

    private readonly IMapper _mapper;

    public PropertyController(
        PropertySaveUseCase propertySaveUseCase,
        PropertyGetUseCase propertyGetUseCase,
        PropertyGetAllUseCase propertyGetAllUseCase,
        PropertyUpdateUseCase propertyUpdateUseCase,
        PropertyDeleteUseCase propertyDeleteUseCase,
        IResponseService responseService,
        IMapper mapper
    )
    {
        _propertySaveUseCase = propertySaveUseCase;
        _propertyGetUseCase = propertyGetUseCase;
        _propertyGetAllUseCase = propertyGetAllUseCase;
        _propertyUpdateUseCase = propertyUpdateUseCase;
        _propertyDeleteUseCase = propertyDeleteUseCase;
        _responseService = responseService;
        _mapper = mapper;
    }

    /// <summary>
    /// Obtiene propiedades filtradas y paginadas
    /// </summary>
    /// <param name="filterDto">Filtros y parámetros de paginación</param>
    /// <returns>Lista paginada de propiedades</returns>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedResponse<PropertyDto>>>> GetAll(
        [FromQuery] PropertyFilterDto filterDto
    )
    {
        filterDto.Validate();
        var filter = _mapper.Map<PropertyFilter>(filterDto);
        var result = await _propertyGetAllUseCase.Invoke(filter);
        var propertiesDto = result.Items.Select(i => _mapper.Map<PropertyDto>(i)).ToList();
        return _responseService.Ok(
            new PaginatedResponse<PropertyDto>(
                propertiesDto,
                result.TotalCount,
                result.PageNumber,
                result.PageSize
            )
        );
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<PropertyDto>>> GetById(string id)
    {
        var property = await _propertyGetUseCase.Invoke(id);
        return _responseService.Ok(_mapper.Map<PropertyDto>(property));
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ApiResponse<PropertyDto>>> Post(
        [FromForm] CreatePropertyDto newProperty
    )
    {
        Property property = await _propertySaveUseCase.Invoke(
            _mapper.Map<CreateProperty>(newProperty)
        );
        return _responseService.Created(_mapper.Map<PropertyDto>(property));
    }

    [HttpPut("{id}")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult> Put(string id, [FromForm] UpdatePropertyDto updatePropertyDto)
    {
        var property = await _propertyGetUseCase.Invoke(id);
        if (property == null)
        {
            throw new NotFoundException("Property", id);
        }

        await _propertyUpdateUseCase.Invoke(id, _mapper.Map<UpdateProperty>(updatePropertyDto));
        return _responseService.Ok("Property updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<PropertyDto>>> Delete(string id)
    {
        var property = await _propertyGetUseCase.Invoke(id);
        if (property == null)
        {
            throw new NotFoundException("Property", id);
        }

        await _propertyDeleteUseCase.Invoke(id);
        return _responseService.Ok(_mapper.Map<PropertyDto>(property));
    }
}
