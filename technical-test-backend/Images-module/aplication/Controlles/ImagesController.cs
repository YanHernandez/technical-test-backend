using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using technical_test_backend.Common;

namespace Module.Images;

[ApiController]
[Route("[controller]")]
public class ImagesController : ControllerBase
{
    private readonly BuketGetUseCase _buketGetUseCase;
    private readonly IResponseService _responseService;
    private readonly IMapper _mapper;

    public ImagesController(
        BuketGetUseCase buketGetUseCase,
        IResponseService responseService,
        IMapper mapper
    )
    {
        _buketGetUseCase = buketGetUseCase;
        _responseService = responseService;
        _mapper = mapper;
    }

    [HttpGet("{path}")]
    public async Task<IActionResult> Get(string path)
    {
        var result = await _buketGetUseCase.Invoke(path);
        return File(result, "image/jpeg");
    }
}
