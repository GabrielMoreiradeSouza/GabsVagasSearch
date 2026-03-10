import { Search, MapPin } from 'lucide-react';

const SearchBar = ({ onSearch, filters, setFilters }) => {
  const handleSubmit = (e) => {
    e.preventDefault();
    onSearch();
  };

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target;
    setFilters((prev) => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : value,
    }));
  };

  return (
    <div className="search-container glass">
      <form onSubmit={handleSubmit}>
        <div className="search-row">
          <div className="input-group">
            <label className="input-label" htmlFor="keyword">Cargo, empresa ou palavra-chave</label>
            <div style={{ position: 'relative' }}>
              <Search style={{ position: 'absolute', left: '1rem', top: '50%', transform: 'translateY(-50%)', color: 'var(--text-muted)' }} size={20} />
              <input
                type="text"
                id="keyword"
                name="keyword"
                className="input-field"
                style={{ width: '100%', paddingLeft: '2.5rem' }}
                placeholder="Ex: Desenvolvedor .NET"
                value={filters.keyword}
                onChange={handleChange}
              />
            </div>
          </div>

          <div className="input-group">
            <label className="input-label" htmlFor="location">Localização</label>
            <div style={{ position: 'relative' }}>
              <MapPin style={{ position: 'absolute', left: '1rem', top: '50%', transform: 'translateY(-50%)', color: 'var(--text-muted)' }} size={20} />
              <input
                type="text"
                id="location"
                name="location"
                className="input-field"
                style={{ width: '100%', paddingLeft: '2.5rem' }}
                placeholder="Ex: São Paulo, SP"
                value={filters.location}
                onChange={handleChange}
              />
            </div>
          </div>

          <button type="submit" className="btn btn-primary" style={{ height: '46px', alignSelf: 'flex-end' }}>
             Buscar Vagas
          </button>
        </div>

        <div className="filters-row" style={{ marginTop: '1.5rem' }}>
          <label className="checkbox-label">
            <input
              type="checkbox"
              name="remote"
              checked={filters.remote}
              onChange={handleChange}
            />
            Apenas vagas remotas
          </label>
        </div>
      </form>
    </div>
  );
};

export default SearchBar;
