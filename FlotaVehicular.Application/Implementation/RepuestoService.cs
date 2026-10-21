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

    public class RepuestoService : IRepuestoService
    {
        private readonly IRepuestoRepository _repository;
        private readonly IMapper _mapper;

        public RepuestoService(
            IRepuestoRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<RepuestoListDto>>> GetAllAsync(
            bool soloStockBajo = false)
        {
            var repuestos = await _repository.GetAllAsync(soloStockBajo);

            var data = _mapper.Map<IEnumerable<RepuestoListDto>>(repuestos);

            return Result<IEnumerable<RepuestoListDto>>.Success(data);
        }

        public async Task<Result<RepuestoDetailDto>> GetByIdAsync(int id)
        {
            var repuesto = await _repository.GetByIdAsync(id);

            if (repuesto is null)
                return Result<RepuestoDetailDto>.Failure(
                    404, "Not Found", "El repuesto no existe.");

            var data = _mapper.Map<RepuestoDetailDto>(repuesto);

            return Result<RepuestoDetailDto>.Success(data);
        }

        public async Task<Result<RepuestoDetailDto>> AddAsync(
            RepuestoDto dto)
        {
            var error = ValidarDatos(dto);

            if (error is not null)
                return Result<RepuestoDetailDto>.Failure(
                    400, "Bad Request", error);

            string codigo = dto.Codigo.Trim().ToUpperInvariant();

            if (await _repository.ExisteCodigoAsync(codigo))
                return Result<RepuestoDetailDto>.Failure(
                    409, "Conflict",
                    "Ya existe un repuesto con ese código.");

            error = await ValidarProveedoresAsync(dto.Proveedores);

            if (error is not null)
                return Result<RepuestoDetailDto>.Failure(
                    400, "Bad Request", error);

            var repuesto = _mapper.Map<Repuesto>(dto);

            repuesto.Codigo = codigo;
            repuesto.Nombre = dto.Nombre.Trim();
            repuesto.UnidadMedida = dto.UnidadMedida.Trim();
            repuesto.Activo = true;

            foreach (var oferta in dto.Proveedores)
            {
                repuesto.RepuestoProveedores.Add(
                    new RepuestoProveedor
                    {
                        IdProveedor = oferta.IdProveedor,
                        PrecioOfrecido = oferta.PrecioOfrecido,
                        TiempoEntregaDias = oferta.TiempoEntregaDias
                    });
            }

            await _repository.AddAsync(repuesto);

            var creado = await _repository.GetByIdAsync(
                repuesto.IdRepuesto);

            if (creado is null)
                return Result<RepuestoDetailDto>.Failure(
                    500, "Internal Server Error",
                    "No se pudo consultar el repuesto creado.");

            var data = _mapper.Map<RepuestoDetailDto>(creado);

            return Result<RepuestoDetailDto>.Success(
                data, 201, "Created",
                "Repuesto registrado correctamente.");
        }

        public async Task<Result<RepuestoDetailDto>> UpdateAsync(
            int id, RepuestoUpdateDto dto)
        {
            var repuesto = await _repository.GetForUpdateAsync(id);

            if (repuesto is null)
                return Result<RepuestoDetailDto>.Failure(
                    404, "Not Found", "El repuesto no existe.");

            if (!repuesto.Activo)
                return Result<RepuestoDetailDto>.Failure(
                    409, "Conflict", "El repuesto está inactivo.");

            var error = ValidarDatos(dto);

            if (error is not null)
                return Result<RepuestoDetailDto>.Failure(
                    400, "Bad Request", error);

            string codigo = dto.Codigo.Trim().ToUpperInvariant();

            if (await _repository.ExisteCodigoAsync(codigo, id))
                return Result<RepuestoDetailDto>.Failure(
                    409, "Conflict",
                    "Ya existe un repuesto con ese código.");

            error = await ValidarProveedoresAsync(dto.Proveedores);

            if (error is not null)
                return Result<RepuestoDetailDto>.Failure(
                    400, "Bad Request", error);

            _mapper.Map<RepuestoUpdateDto, Repuesto>(dto, repuesto);

            repuesto.Codigo = codigo;
            repuesto.Nombre = dto.Nombre.Trim();
            repuesto.UnidadMedida = dto.UnidadMedida.Trim();

            var idsSolicitados = dto.Proveedores
                .Select(p => p.IdProveedor)
                .ToHashSet();


            var paraQuitar = repuesto.RepuestoProveedores
                .Where(rp => !idsSolicitados.Contains(rp.IdProveedor))
                .ToList();

            _repository.RemoveLinks(paraQuitar);


            foreach (var oferta in dto.Proveedores)
            {
                var relacion = repuesto.RepuestoProveedores
                    .FirstOrDefault(rp =>
                        rp.IdProveedor == oferta.IdProveedor);

                if (relacion is null)
                {
                    repuesto.RepuestoProveedores.Add(
                        new RepuestoProveedor
                        {
                            IdRepuesto = id,
                            IdProveedor = oferta.IdProveedor,
                            PrecioOfrecido = oferta.PrecioOfrecido,
                            TiempoEntregaDias = oferta.TiempoEntregaDias
                        });
                }
                else
                {
                    relacion.PrecioOfrecido = oferta.PrecioOfrecido;
                    relacion.TiempoEntregaDias = oferta.TiempoEntregaDias;
                }
            }

            await _repository.SaveChangesAsync();

            return await GetByIdAsync(id);
        }


        public async Task<Result<int>> DeleteAsync(int id)
        {
            var repuesto = await _repository.GetForUpdateAsync(id);

            if (repuesto is null)
                return Result<int>.Failure(
                    404, "Not Found", "El repuesto no existe.");

            if (!repuesto.Activo)
                return Result<int>.Failure(
                    409, "Conflict",
                    "El repuesto ya está inactivo.");

            repuesto.Activo = false;

            await _repository.SaveChangesAsync();

            return Result<int>.Success(
                id, 200, "OK",
                "Repuesto desactivado correctamente.");
        }

        private static string? ValidarDatos(RepuestoDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Codigo) ||
                string.IsNullOrWhiteSpace(dto.Nombre) ||
                string.IsNullOrWhiteSpace(dto.UnidadMedida))
                return "Código, nombre y unidad de medida son obligatorios.";

            if (dto.StockActual < 0 || dto.StockMinimo < 0)
                return "El stock no puede ser negativo.";

            return null;
        }

        private async Task<string?> ValidarProveedoresAsync(
            List<RepuestoProveedorDto>? ofertas)
        {
            if (ofertas is null)
                return "Debe enviar una lista de proveedores.";

            if (ofertas.Any(p =>
                p.IdProveedor <= 0 ||
                p.PrecioOfrecido < 0 ||
                p.TiempoEntregaDias < 0))
                return "La información de la oferta es inválida.";

            var ids = ofertas
                .Select(p => p.IdProveedor)
                .ToList();

            if (ids.Count != ids.Distinct().Count())
                return "No se puede asociar dos veces el mismo proveedor.";

            var validos =
                await _repository.GetProveedoresActivosAsync(ids);

            if (validos.Count != ids.Count)
                return "Uno o más proveedores no existen o están inactivos.";

            return null;
        }
    }
