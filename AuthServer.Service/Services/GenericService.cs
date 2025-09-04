using AuthServer.Core.Repositories;
using AuthServer.Core.Services;
using AuthServer.Core.UnitOfWork;
using AuthServer.Service.AutoMapper;
using Microsoft.EntityFrameworkCore;
using SharedLibrary.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AuthServer.Service.Services
{
    public class GenericService<TEntity, TDto>(IGenericRepository<TEntity> _genericRepository,IUnitOfWork _unitOfWork) : IGenericService<TEntity, TDto> where TEntity : class where TDto : class
    {
        public async Task<Response<TDto>> AddAsync(TDto dto)
        {
            //Once gelen dto yu entity e cevir, ekle kaydet, sonra tekrar dto ya cevirip response don

            var newEntity = ObjectMapper.Mapper.Map<TEntity>(dto);

            await _genericRepository.AddAsync(newEntity);

            await _unitOfWork.CommitAsync();

            var newDto = ObjectMapper.Mapper.Map<TDto>(newEntity);

            return Response<TDto>.Success(newDto, 200);
        }

        public async Task<Response<IEnumerable<TDto>>> GetAllAsync()
        {
            var values = ObjectMapper.Mapper.Map<List<TDto>>(await _genericRepository.GetAllAsync());

            return Response<IEnumerable<TDto>>.Success(values, 200);
        }

        public async Task<Response<TDto>> GetByIdAsync(int id)
        {
            var value = ObjectMapper.Mapper.Map<TDto>(await _genericRepository.GetByIdAsync(id));

            if(value == null)
            {
                return Response<TDto>.Fail("id Not Found", 404, true);
            }

            return Response<TDto>.Success(value, 200);
        }

        public async Task<Response<NoDataDto>> Remove(int id)
        {
            var value = await _genericRepository.GetByIdAsync(id);

            if(value == null)
            {
                return Response<NoDataDto>.Fail("ID Not Found", 404, true);
            }

            _genericRepository.Remove(value);
            await _unitOfWork.CommitAsync();

            return Response<NoDataDto>.Success(204);
        }

        public async Task<Response<NoDataDto>> Update(TDto dto, int id)
        {
            var isExistEntity = await _genericRepository.GetByIdAsync(id);

            if(isExistEntity == null)
            {
                return Response<NoDataDto>.Fail("ID Not Found",404,true);
            }

            var updateEntity = ObjectMapper.Mapper.Map<TEntity>(dto);

            _genericRepository.Update(updateEntity);

            await _unitOfWork.CommitAsync();

            return Response<NoDataDto>.Success(204);
        }

        public async Task<Response<IEnumerable<TDto>>> Where(Expression<Func<TEntity, bool>> predicate)
        {
            var values = _genericRepository.Where(predicate);

            return Response<IEnumerable<TDto>>.Success(ObjectMapper.Mapper.Map<IEnumerable<TDto>>(await values.ToListAsync()),200);
        }
    }
}
