import { Search } from 'lucide-react';

export const Loader = () => (
    <div className="loader-container">
        <div className="pulse-ring">
            <Search size={28} color="var(--primary)" style={{ position: 'absolute', top: '50%', left: '50%', transform: 'translate(-50%, -50%)' }} />
        </div>
        <div className="loader-text">Agregando vagas de múltiplas fontes...</div>
    </div>
);

export const Pagination = ({ currentPage, totalPages, onPageChange }) => {
    if (totalPages <= 1) return null;

    return (
        <div className="pagination">
            <button
                className="btn btn-outline"
                onClick={() => onPageChange(currentPage - 1)}
                disabled={currentPage === 1}
            >
                Anterior
            </button>

            <span className="page-info">
                Página {currentPage} de {totalPages}
            </span>

            <button
                className="btn btn-outline"
                onClick={() => onPageChange(currentPage + 1)}
                disabled={currentPage === totalPages}
            >
                Próxima
            </button>
        </div>
    );
};
