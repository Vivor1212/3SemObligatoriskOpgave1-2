using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Sem3Library
{
    public class TrophyRepository
    {
        private readonly List<Trophy> _trophies = new List<Trophy>();
        private int _nextId = 1;
        public TrophyRepository()
        {
            _trophies.Add(new Trophy { Id = _nextId++, Competetion = "Champions League", Year = 2020 });
            _trophies.Add(new Trophy { Id = _nextId++, Competetion = "Premier League", Year = 2019 });
            _trophies.Add(new Trophy { Id = _nextId++, Competetion = "La Liga", Year = 2018 });
            _trophies.Add(new Trophy { Id = _nextId++, Competetion = "Serie A", Year = 2017 });
            _trophies.Add(new Trophy { Id = _nextId++, Competetion = "Bundesliga", Year = 2016 });
        }

        public List<Trophy> Trophies => new List<Trophy>(_trophies);


        public List<Trophy> Get(string sortBy = "Id", int? yearFilter = null)
        {
            IEnumerable<Trophy> query = _trophies;
            if (yearFilter.HasValue)
            {
                query = query.Where(t => t.Year == yearFilter.Value);
            }
            query = sortBy.ToLower() switch
            {
                "competition" => query.OrderBy(t => t.Competetion),
                "year" => query.OrderBy(t => t.Year),
                _ => query.OrderBy(t => t.Id),
            };
            return query.Select(t => new Trophy { Id = t.Id, Competetion = t.Competetion, Year = t.Year }).ToList();
        }

        public void GetById(int id)
        {
            var trophy = _trophies.FirstOrDefault(t => t.Id == id);
        }

        public void Add(Trophy trophy)
        {
            trophy.Id = _nextId++;
            _trophies.Add(trophy);
        }

        public void Remove(int id)
        {
            var trophy = Trophies.FirstOrDefault(t => t.Id == id);
            _trophies.Remove(trophy);
        }

        public void Update(int id, Trophy values)
        {
            var existingTrophy = _trophies.FirstOrDefault(t => t.Id == values.Id);
            existingTrophy.Competetion = values.Competetion;
            existingTrophy.Year = values.Year;
        }
    }
}