using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Module.Properties;
using Module.PropertiesTrace;
using technical_test_backend.Common;

namespace Module.PropertiesTrace;

[ApiController]
[Route("[controller]")]
public class PropertyTraceController : ControllerBase
{
    private readonly PropertyTraceSaveUseCase _propertyTraceSaveUseCase;
    private readonly PropertyTraceGetByIdUseCase _propertyTraceGetByIdUseCase;
    private readonly PropertyTraceUpdateUseCase _propertyTraceUpdateUseCase;
    private readonly PropertyTraceDeleteUseCase _propertyTraceDeleteUseCase;
    private readonly IResponseService _responseService;

    private readonly IMapper _mapper;

    public PropertyTraceController(
        PropertyTraceSaveUseCase propertyTraceSaveUseCase,
        PropertyTraceGetByIdUseCase propertyTraceGetByIdUseCase,
        PropertyTraceUpdateUseCase propertyTraceUpdateUseCase,
        PropertyTraceDeleteUseCase propertyTraceDeleteUseCase,
        IResponseService responseService,
        IMapper mapper
    )
    {
        _propertyTraceSaveUseCase = propertyTraceSaveUseCase;
        _propertyTraceGetByIdUseCase = propertyTraceGetByIdUseCase;
        _propertyTraceUpdateUseCase = propertyTraceUpdateUseCase;
        _propertyTraceDeleteUseCase = propertyTraceDeleteUseCase;
        _responseService = responseService;
        _mapper = mapper;
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ApiResponse<PropertyTraceDto>>> Post(
        [FromForm] CreatePropertyTraceDto newProperty
    )
    {
        PropertyTrace propertyTrace = await _propertyTraceSaveUseCase.Invoke(
            _mapper.Map<CreatePropertyTrace>(newProperty)
        );
        return _responseService.Created(_mapper.Map<PropertyTraceDto>(propertyTrace));
    }

    [HttpPut("{id}")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult> Put(
        string id,
        [FromForm] UpdatePropertyTraceDto updatePropertyDto
    )
    {
        var propertyTrace = await _propertyTraceGetByIdUseCase.Invoke(id);
        await _propertyTraceUpdateUseCase.Invoke(
            id,
            _mapper.Map<UpdatePropertyTrace>(updatePropertyDto)
        );
        return _responseService.Ok("PropertyTrace updated successfully");
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<PropertyTraceDto>>> Delete(string id)
    {
        var propertyTrace = await _propertyTraceGetByIdUseCase.Invoke(id);
        await _propertyTraceDeleteUseCase.Invoke(id);
        return _responseService.Ok(_mapper.Map<PropertyTraceDto>(propertyTrace));
    }
}
