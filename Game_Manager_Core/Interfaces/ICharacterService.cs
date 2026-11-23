using GameManager.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game_Manager_Core.Interfaces
{
    public interface ICharacterService
    {
        Task<List<Character>> GetAllCharactersAsync(
            string? search = null,
            string? role = null,
            string? sortOrder = null);
        Task<Character?> GetCharacterByIdAsync(int id);
        Task<Character?> GetCharacterDetailsAsync(int id);
        Task AddCharacterAsync(Character character);
        Task UpdateCharacterAsync(Character character);
        Task DeleteCharacterAsync(int id);
    }
}
