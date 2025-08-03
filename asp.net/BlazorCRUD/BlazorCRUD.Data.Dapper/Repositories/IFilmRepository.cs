using BlazorCRUD.Model; 
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorCRUD.Data.Dapper.Repositories
{
    public interface IFilmRepository
    {
        Task<IEnumerable<Film>> GetAllFilms();
        Task<Film> GetFilmDetail(int id);
        Task<int> InsertFilm(Film film);
        Task<int> UpdateFilm(Film film);
        Task<int> DeleteFilm(int id);
    }
}
