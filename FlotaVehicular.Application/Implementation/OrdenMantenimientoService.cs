using FlotaVehicular.Application.Interfaces;
using FlotaVehicular.Domain.DTO;
using FlotaVehicular.Domain.DTO.PatternResult;
using FlotaVehicular.Domain.Entities;
using FlotaVehicular.Infrastructure.Interfaces;
using MapsterMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlotaVehicular.Application.Implementation;
public class OrdenMantenimientoService : IOrdenMantenimientoService
{
    private readonly IOrdenMantenimientoRepository _repository;
    private readonly IMapper _mapper;

    public OrdenMantenimientoService(
        IOrdenMantenimientoRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    // GET ALL
    public async Task<Result<IEnumerable<OrdenMantenimientoListDto>>>
        GetAllAsync(int? idVehiculo = null)
    {
        var ordenes = await _repository.GetAllAsync(idVehiculo);

        var data = _mapper.Map<
            IEnumerable<OrdenMantenimientoListDto>>(ordenes);

        return Result<IEnumerable<OrdenMantenimientoListDto>>
            .Success(data);
    }

    // GET BY ID
    public async Task<Result<OrdenMantenimientoDetailDto>>
        GetByIdAsync(int id)
    {
        var orden = await _repository.GetByIdAsync(id);

        if (orden is null)
        {
            return Result<OrdenMantenimientoDetailDto>.Failure(
                404,
                "Not Found",
                "La orden de mantenimiento no existe.");
        }

        var data = _mapper.Map<OrdenMantenimientoDetailDto>(orden);

        return Result<OrdenMantenimientoDetailDto>.Success(data);
    }

    // CREATE
    public async Task<Result<OrdenMantenimientoDetailDto>>
        AddAsync(OrdenMantenimientoDto dto)
    {
        // Validar los datos recibidos
        if (dto.IdVehiculo <= 0)
        {
            return Result<OrdenMantenimientoDetailDto>.Failure(
                400,
                "Bad Request",
                "Debe indicar un vehículo válido.");
        }

        if (string.IsNullOrWhiteSpace(dto.TipoMantenimiento) ||
            string.IsNullOrWhiteSpace(dto.Prioridad) ||
            string.IsNullOrWhiteSpace(dto.Motivo))
        {
            return Result<OrdenMantenimientoDetailDto>.Failure(
                400,
                "Bad Request",
                "Tipo, prioridad y motivo son obligatorios.");
        }

        // Comprobar que el vehículo exista
        var vehiculo = await _repository.GetVehiculoAsync(
            dto.IdVehiculo);

        if (vehiculo is null)
        {
            return Result<OrdenMantenimientoDetailDto>.Failure(
                404,
                "Not Found",
                "El vehículo indicado no existe.");
        }

        // No crear órdenes para vehículos dados de baja
        if (!vehiculo.Activo ||
            vehiculo.Estado == "Dado de Baja")
        {
            return Result<OrdenMantenimientoDetailDto>.Failure(
                409,
                "Conflict",
                "No se puede crear una orden para un vehículo dado de baja.");
        }

        // Si el vehículo está en mantenimiento,
        // solamente se permite una nueva orden de emergencia
        if (vehiculo.Estado == "En Mantenimiento" &&
            !dto.TipoMantenimiento.Trim().Equals(
                "Emergencia",
                StringComparison.OrdinalIgnoreCase))
        {
            return Result<OrdenMantenimientoDetailDto>.Failure(
                409,
                "Conflict",
                "El vehículo ya está en mantenimiento. Solo se permite una orden de emergencia.");
        }

        // Convertir el DTO a entidad
        var orden = _mapper.Map<OrdenMantenimiento>(dto);

        orden.TipoMantenimiento =
            dto.TipoMantenimiento.Trim();

        orden.Prioridad = dto.Prioridad.Trim();
        orden.Motivo = dto.Motivo.Trim();

        // Valores iniciales de una solicitud
        orden.FechaSolicitud = DateTime.Now;
        orden.FechaProgramada = null;
        orden.FechaCierre = null;
        orden.CostoTotal = 0;
        orden.EstadoActual = "Solicitada";

        // Guardar en SQL Server
        var creada = await _repository.AddAsync(orden);

        // Consultar de nuevo para incluir el vehículo
        var guardada = await _repository.GetByIdAsync(
            creada.IdOrden);

        if (guardada is null)
        {
            return Result<OrdenMantenimientoDetailDto>.Failure(
                500,
                "Internal Server Error",
                "No se pudo recuperar la orden registrada.");
        }

        // Convertir la entidad a DTO
        var data = _mapper.Map<OrdenMantenimientoDetailDto>(
            guardada);

        return Result<OrdenMantenimientoDetailDto>.Success(
            data,
            201,
            "Created",
            "Solicitud de mantenimiento registrada correctamente.");
    }
}
