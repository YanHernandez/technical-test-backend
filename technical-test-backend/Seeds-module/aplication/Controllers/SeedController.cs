using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using technical_test_backend.Common;

namespace Module.Seeds;

[ApiController]
[Route("[controller]")]
public class SeedController : ControllerBase
{
    private readonly SeedGenerateUseCase _seedGenerateUseCase;
    private readonly IResponseService _responseService;
    private readonly IMapper _mapper;

    public SeedController(
        SeedGenerateUseCase seedGenerateUseCase,
        IResponseService responseService,
        IMapper mapper
    )
    {
        _seedGenerateUseCase = seedGenerateUseCase;
        _responseService = responseService;
        _mapper = mapper;
    }

    /// <summary>
    /// Genera propiedades fake para pruebas
    /// </summary>
    /// <param name="requestDto">Número de propiedades a crear (por defecto 30)</param>
    /// <returns>Respuesta con el número de propiedades creadas</returns>
    [HttpPost("generate")]
    public async Task<ActionResult<ApiResponse<SeedResponseDto>>> GenerateProperties(
        [FromBody] SeedRequestDto? requestDto = null
    )
    {
        var request = requestDto != null 
            ? _mapper.Map<SeedRequest>(requestDto) 
            : new SeedRequest { Count = 30 };
            
        var result = await _seedGenerateUseCase.Invoke(request);
        return _responseService.Created(_mapper.Map<SeedResponseDto>(result));
    }
}
