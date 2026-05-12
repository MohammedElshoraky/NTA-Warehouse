using AutoMapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using warehouse.Domain.Entities;
using Warehouse.Application.Contracts.Warehouse;
using Warehouse.Application.Interfaces;

namespace warehouse.Infrastructure.Persistence.Repositories;

public class WarehouseService : IWarehouseService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public WarehouseService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<List<WarehouseDto>> GetAllAsync()
    {
        var entities = await _unitOfWork.Warehouses.GetAllAsync();
        return _mapper.Map<List<WarehouseDto>>(entities);
    }

    public async Task<WarehouseDto?> GetByIdAsync(int id)
    {
        var entity = await _unitOfWork.Warehouses.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<WarehouseDto>(entity);
    }

    public async Task<WarehouseDto?> GetByCodeAsync(string code)
    {
        var entity = await _unitOfWork.Warehouses.GetByCodeAsync(code);
        return entity == null ? null : _mapper.Map<WarehouseDto>(entity);
    }

    public async Task<WarehouseDto> CreateAsync(CreateWarehouseRequest dto)
    {
        var entity = _mapper.Map<WarehouseEntity>(dto);
        await _unitOfWork.Warehouses.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<WarehouseDto>(entity);
    }

    public async Task<WarehouseDto> CreateAsync(WarehouseDto warehouseDto)
    {
        var entity = _mapper.Map<WarehouseEntity>(warehouseDto);
        await _unitOfWork.Warehouses.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<WarehouseDto>(entity);
    }

    public async Task<WarehouseDto?> UpdateAsync(int id, UpdateWarehouseRequest dto)
    {
        var entity = await _unitOfWork.Warehouses.GetByIdAsync(id);
        if (entity == null) return null;

        _mapper.Map(dto, entity);
        _unitOfWork.Warehouses.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<WarehouseDto>(entity);
    }

    public async Task<WarehouseDto?> UpdateAsync(int id, WarehouseDto warehouseDto)
    {
        var entity = await _unitOfWork.Warehouses.GetByIdAsync(id);
        if (entity == null) return null;

        _mapper.Map(warehouseDto, entity);
        _unitOfWork.Warehouses.Update(entity);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<WarehouseDto>(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _unitOfWork.Warehouses.GetByIdAsync(id);
        if (entity == null) return false;

        _unitOfWork.Warehouses.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}
