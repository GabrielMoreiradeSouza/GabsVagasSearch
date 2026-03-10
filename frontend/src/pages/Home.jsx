import { useState, useEffect } from 'react';
import axios from 'axios';
import SearchBar from '../components/SearchBar';
import JobCard from '../components/JobCard';
import { Loader, Pagination } from '../components/LoaderPagination';

const Home = () => {
    const [filters, setFilters] = useState({
        keyword: '',
        location: '',
        remote: false,
        page: 1,
    });

    const [jobs, setJobs] = useState([]);
    const [totalCount, setTotalCount] = useState(0);
    const [totalPages, setTotalPages] = useState(0);
    const [loading, setLoading] = useState(false);
    const [searched, setSearched] = useState(false);
    const [error, setError] = useState(null);

    const performSearch = async (pageNum = 1) => {
        setLoading(true);
        setSearched(true);
        setError(null);

        try {
            // Build query string
            const params = new URLSearchParams({
                page: pageNum.toString(),
                pageSize: '12'
            });

            if (filters.keyword) params.append('keyword', filters.keyword);
            if (filters.location) params.append('location', filters.location);
            if (filters.remote) params.append('remote', 'true');

            // Ensure API allows CORS from localhost:5173
            const response = await axios.get(`http://localhost:5237/api/jobs/search?${params.toString()}`);

            setJobs(response.data.items || []);
            setTotalCount(response.data.totalCount || 0);
            setTotalPages(response.data.totalPages || 0);
        } catch (err) {
            console.error(err);
            setError('Houve um erro ao buscar as vagas. Verifique se a API backend está rodando.');
            setJobs([]);
        } finally {
            setLoading(false);
        }
    };

    const handleSearch = () => {
        setFilters(prev => ({ ...prev, page: 1 }));
        performSearch(1);
    };

    const handlePageChange = (newPage) => {
        if (newPage >= 1 && newPage <= totalPages) {
            setFilters(prev => ({ ...prev, page: newPage }));
            performSearch(newPage);
            window.scrollTo({ top: 0, behavior: 'smooth' });
        }
    };

    // Initial load examples (optional, we can make it empty initially)
    useEffect(() => {
        performSearch(1);
    }, []);

    return (
        <div className="app-container">
            <header className="header-hero">
                <h1>Buscador de Vagas Integrado</h1>
                <p>Pesquise uma vez e encontre resultados do LinkedIn, Catho, Glassdoor e InfoJobs em tempo real.</p>
            </header>

            <SearchBar
                filters={filters}
                setFilters={setFilters}
                onSearch={handleSearch}
            />

            {error && (
                <div className="no-results" style={{ color: '#EF4444', borderColor: 'rgba(239, 68, 68, 0.3)' }}>
                    {error}
                </div>
            )}

            {loading ? (
                <Loader />
            ) : (
                <>
                    {searched && jobs.length > 0 && (
                        <div className="stats">
                            Encontramos <strong>{totalCount}</strong> vagas consolidando as 4 plataformas.
                        </div>
                    )}

                    <div className="job-grid">
                        {jobs.map(job => (
                            <JobCard key={job.id} job={job} />
                        ))}
                    </div>

                    {!loading && searched && jobs.length === 0 && !error && (
                        <div className="no-results">
                            Nenhuma vaga encontrada para estes filtros.
                        </div>
                    )}

                    <Pagination
                        currentPage={filters.page}
                        totalPages={totalPages}
                        onPageChange={handlePageChange}
                    />
                </>
            )}
        </div>
    );
};

export default Home;
