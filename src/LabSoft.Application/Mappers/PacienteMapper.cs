using LabSoft.Application.DTOs;
using LabSoft.Application.Helpers;
using LabSoft.Domain.Entities;

namespace LabSoft.Application.Mappers;

public static class PacienteMapper
{
    public static PacienteDto ToDto(this Paciente paciente) => new()
    {
        Id = paciente.Id,
        Cedula = paciente.Cedula,
        EsRecienNacido = paciente.EsRecienNacido,
        Nombre = paciente.Nombre,
        Apellido = paciente.Apellido,
        FechaNacimiento = paciente.FechaNacimiento,
        EdadFormateada = paciente.EdadFormateada,
        Sexo = paciente.Sexo,
        TotalOrdenes = paciente.TotalOrdenes,
        UltimaVisita = paciente.UltimaVisita,
        Telefono = paciente.Telefono,
        TelefonoAlternativo = paciente.TelefonoAlternativo,
        Correo = paciente.Correo,
        CorreoAlternativo = paciente.CorreoAlternativo,
        Domicilio = paciente.Domicilio,
        NotaMedica = paciente.NotaMedica,
        NumeroAfiliado = paciente.NumeroAfiliado,
        Parentesco = paciente.Parentesco,
        TitularId = paciente.TitularId,
        TitularNombre = paciente.Titular != null
            ? $"{paciente.Titular.Nombre} {paciente.Titular.Apellido}"
            : null,
        TitularCedula = paciente.Titular?.Cedula
    };

    public static void ApplyFromDto(this Paciente paciente, PacienteDto dto)
    {
        paciente.Cedula = dto.EsRecienNacido
            ? null
            : StringHelper.NormalizarOpcional(dto.Cedula);
        paciente.EsRecienNacido = dto.EsRecienNacido;
        paciente.Nombre = dto.Nombre.Trim();
        paciente.Apellido = dto.Apellido.Trim();
        paciente.FechaNacimiento = DateTime.SpecifyKind(dto.FechaNacimiento, DateTimeKind.Utc);
        paciente.Sexo = dto.Sexo;
        paciente.Telefono = StringHelper.NormalizarOpcional(dto.Telefono);
        paciente.TelefonoAlternativo = StringHelper.NormalizarOpcional(dto.TelefonoAlternativo);
        paciente.Correo = StringHelper.NormalizarOpcional(dto.Correo);
        paciente.CorreoAlternativo = StringHelper.NormalizarOpcional(dto.CorreoAlternativo);
        paciente.Domicilio = StringHelper.NormalizarOpcional(dto.Domicilio);
        paciente.NotaMedica = StringHelper.NormalizarOpcional(dto.NotaMedica);
        paciente.NumeroAfiliado = StringHelper.NormalizarOpcional(dto.NumeroAfiliado);
        paciente.Parentesco = dto.Parentesco;
        paciente.TitularId = dto.TitularId;
    }
}