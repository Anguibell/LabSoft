using Microsoft.AspNetCore.Mvc;
using LabSoft.Domain.Entities;
using LabSoft.Application.Interfaces;
using LabSoft.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using LabSoft.Application.Helpers;
using LabSoft.Application.Mappers;

namespace LabSoft.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class PacientesController : ControllerBase
{
    private readonly IPacienteRepository _pacienteRepository;
    private readonly IResultadoService _resultadoService;

    public PacientesController(IPacienteRepository pacienteRepository, IResultadoService resultadoService)
    {
        _pacienteRepository = pacienteRepository;
        _resultadoService = resultadoService;
    }

    // GET: api/pacientes
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<PacienteDto>>> GetPacientes([FromQuery] PacienteQueryFilter filter)
    {
        var (pacientes, totalRecords) = await _pacienteRepository.GetPacientesPaginadosAsync(filter);

        // Mapeo manual de Entidad a DTO
        var itemsDto = pacientes.Select(p => new PacienteDto
        {
            Id = p.Id,
            Cedula = p.Cedula,
            EsRecienNacido = p.EsRecienNacido,
            Nombre = p.Nombre,
            Apellido = p.Apellido,
            FechaNacimiento = p.FechaNacimiento,
            EdadFormateada = p.EdadFormateada,
            Sexo = p.Sexo,
            Telefono = p.Telefono,
            TelefonoAlternativo = p.TelefonoAlternativo,
            Correo = p.Correo,
            CorreoAlternativo = p.CorreoAlternativo,
            Domicilio = p.Domicilio,
            NotaMedica = p.NotaMedica,
            NumeroAfiliado = p.NumeroAfiliado,
            Parentesco = p.Parentesco,
            TitularId = p.TitularId,
            TitularNombre = p.Titular != null ? $"{p.Titular.Nombre} {p.Titular.Apellido}" : null,
            TitularCedula = p.Titular?.Cedula,

            // ASIGNACIONES NUEVAS: Calculamos la data al vuelo
            TotalOrdenes = p.TotalOrdenes,
            UltimaVisita = p.UltimaVisita

        }).ToList();

        var result = new PagedResultDto<PacienteDto>
        {
            Items = itemsDto,
            TotalRecords = totalRecords, // Corregido: tu clase dice TotalRecords
            PageNumber = filter.PageNumber,
            PageSize = filter.PageSize
            // TotalPages no se asigna porque tu clase lo calcula automáticamente con Math.Ceiling
        };

        return Ok(result);
    }

    // GET: api/pacientes/5
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PacienteDto>> GetPacienteById(Guid id)
    {
        var p = await _pacienteRepository.GetByIdAsync(id);

        if (p == null) return NotFound();

        var dto = new PacienteDto
        {
            Id = p.Id,
            Cedula = p.Cedula,
            EsRecienNacido = p.EsRecienNacido,
            Nombre = p.Nombre,
            Apellido = p.Apellido,
            FechaNacimiento = p.FechaNacimiento,
            EdadFormateada = p.EdadFormateada,
            Sexo = p.Sexo,
            Telefono = p.Telefono,
            TelefonoAlternativo = p.TelefonoAlternativo,
            Correo = p.Correo,
            CorreoAlternativo = p.CorreoAlternativo,
            Domicilio = p.Domicilio,
            NotaMedica = p.NotaMedica,
            NumeroAfiliado = p.NumeroAfiliado,
            Parentesco = p.Parentesco,
            TitularId = p.TitularId,
            TitularNombre = p.Titular != null ? $"{p.Titular.Nombre} {p.Titular.Apellido}" : null,
            TitularCedula = p.Titular?.Cedula
        };

        return Ok(dto);
    }

    private async Task<ActionResult?> ValidarPacienteAsync(PacienteDto dto, Guid? pacienteIdActual = null)
    {
        var cedulaNormalizada = dto.EsRecienNacido
            ? null
            : StringHelper.NormalizarOpcional(dto.Cedula);

        // 1. Cédula obligatoria si NO está marcado como recién nacido / menor sin ID
        if (!dto.EsRecienNacido && cedulaNormalizada == null)
        {
            return BadRequest(new { message = "La cédula es obligatoria para pacientes con documento de identidad." });
        }

        // 2. Representante obligatorio si es recién nacido / menor sin ID
        if (dto.EsRecienNacido && !dto.TitularId.HasValue)
        {
            return BadRequest(new { message = "Debe seleccionar un representante legal (titular) para un paciente sin identificación." });
        }

        // 3. Cédula única (solo cuando hay cédula real)
        if (cedulaNormalizada != null)
        {
            bool existe = pacienteIdActual.HasValue
                ? await _pacienteRepository.ExisteCedulaAsync(cedulaNormalizada, pacienteIdActual.Value)
                : await _pacienteRepository.ExisteCedulaAsync(cedulaNormalizada);

            if (existe)
            {
                var mensaje = pacienteIdActual.HasValue
                    ? "La cédula ingresada ya pertenece a otro paciente registrado."
                    : "La cédula ingresada ya se encuentra registrada en otro paciente.";
                return BadRequest(new { message = mensaje });
            }
        }

        // 4. Validación del representante legal
        if (dto.TitularId.HasValue)
        {
            if (pacienteIdActual.HasValue && dto.TitularId.Value == pacienteIdActual.Value)
            {
                return BadRequest(new { message = "Un paciente no puede ser su propio representante legal." });
            }

            var titular = await _pacienteRepository.GetByIdAsync(dto.TitularId.Value);
            if (titular == null)
            {
                return BadRequest(new { message = "El representante legal seleccionado no existe en el sistema." });
            }

            if (titular.EsRecienNacido || string.IsNullOrWhiteSpace(titular.Cedula))
            {
                return BadRequest(new { message = "El paciente seleccionado no posee un documento de identidad válido para ser representante legal." });
            }
        }

        return null;
    }

    // POST: api/pacientes
    [HttpPost]
    public async Task<ActionResult> CreatePaciente([FromBody] PacienteDto dto)
    {
        var errorValidacion = await ValidarPacienteAsync(dto);
        if (errorValidacion != null) return errorValidacion;

        var paciente = new Paciente { Id = Guid.NewGuid() };
        paciente.ApplyFromDto(dto);

        await _pacienteRepository.AddAsync(paciente);

        return CreatedAtAction(nameof(GetPacienteById), new { id = paciente.Id }, paciente.ToDto());
    }

    // PUT: api/pacientes/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdatePaciente(Guid id, [FromBody] PacienteDto dto)
    {
        if (id != dto.Id)
        {
            return BadRequest(new { message = "El ID de la URL no coincide con el ID del objeto." });
        }

        var errorValidacion = await ValidarPacienteAsync(dto, id);
        if (errorValidacion != null) return errorValidacion;

        var pacienteExistente = await _pacienteRepository.GetByIdAsync(id);
        if (pacienteExistente == null)
        {
            return NotFound(new { message = "El paciente que intenta editar no fue encontrado." });
        }

        pacienteExistente.ApplyFromDto(dto);
        await _pacienteRepository.UpdateAsync(pacienteExistente);

        return NoContent();
    }

    // GET: api/pacientes/{id}/historial
    [HttpGet("{id:guid}/historial")]
    public async Task<ActionResult<IEnumerable<HistorialPacienteDto>>> GetHistorialClinico(Guid id)
    {
        // 1. Verificamos que el paciente exista
        var paciente = await _pacienteRepository.GetByIdAsync(id);
        if (paciente == null)
        {
            return NotFound(new { mensaje = "El paciente no existe." });
        }

        // 2. Buscamos y devolvemos su historial
        var historial = await _resultadoService.GetHistorialPorPacienteIdAsync(id);
        return Ok(historial);
    }

}