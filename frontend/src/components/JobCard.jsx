import { Building2, MapPin, DollarSign, Calendar, ExternalLink } from 'lucide-react';

const JobCard = ({ job }) => {
    // Format the date based on PostedDate or use a fallback
    const dateFormatted = job.postedDate
        ? new Date(job.postedDate).toLocaleDateString('pt-BR', { day: '2-digit', month: 'short' })
        : 'Recente';

    // Define unique colors for each source provider
    const sourceClass = `source-${job.source.toLowerCase()}`;

    return (
        <div className="job-card glass">
            <div className="job-header">
                <div>
                    <h3 className="job-title">{job.title}</h3>
                    <div className="job-company">
                        <Building2 size={16} />
                        {job.company}
                    </div>
                </div>
                <div className={`job-source-badge ${sourceClass}`}>
                    {job.source}
                </div>
            </div>

            <div className="job-meta">
                <div className="meta-item">
                    <MapPin size={16} />
                    {job.remote ? 'Trabalho Remoto' : job.location}
                </div>

                {job.salary && job.salary !== 'A combinar' && (
                    <div className="meta-item">
                        <DollarSign size={16} />
                        {job.salary}
                    </div>
                )}
            </div>

            <p className="job-desc">{job.description}</p>

            <div className="job-footer">
                <div className="meta-item job-date">
                    <Calendar size={14} />
                    {dateFormatted}
                </div>

                <a href={job.url} target="_blank" rel="noopener noreferrer" className="job-apply">
                    Candidatar-se <ExternalLink size={16} />
                </a>
            </div>
        </div>
    );
};

export default JobCard;
