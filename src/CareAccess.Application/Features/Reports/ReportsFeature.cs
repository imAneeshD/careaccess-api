using CareAccess.Application.Common.Interfaces;
using CareAccess.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using CareAccess.Application.Common.DTOs;

namespace CareAccess.Application.Features.Reports;

public record UploadReportCommand(Guid PatientId, Guid CreatedBy) : IRequest<Guid>;

public class UploadReportCommandHandler : IRequestHandler<UploadReportCommand, Guid>
{
    private readonly IApplicationDbContext _context;

    public UploadReportCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(UploadReportCommand request, CancellationToken cancellationToken)
    {
        var report = new MedicalReport
        {
            Id = Guid.NewGuid(),
            PatientId = request.PatientId,
            CreatedBy = request.CreatedBy,
            IsFinalized = false
        };

        _context.MedicalReports.Add(report);
        await _context.SaveChangesAsync(cancellationToken);

        return report.Id;
    }
}

public record FinalizeReportCommand(Guid ReportId) : IRequest<bool>;

public class FinalizeReportCommandHandler : IRequestHandler<FinalizeReportCommand, bool>
{
    private readonly IApplicationDbContext _context;

    public FinalizeReportCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(FinalizeReportCommand request, CancellationToken cancellationToken)
    {
        var report = await _context.MedicalReports.FindAsync(new object[] { request.ReportId }, cancellationToken);
        if (report == null) return false;

        report.IsFinalized = true;
        await _context.SaveChangesAsync(cancellationToken);

        return true;
    }
}

public record GetReportsQuery() : IRequest<List<ReportDto>>;

public class GetReportsQueryHandler : IRequestHandler<GetReportsQuery, List<ReportDto>>
{
    private readonly IApplicationDbContext _context;

    public GetReportsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<ReportDto>> Handle(GetReportsQuery request, CancellationToken cancellationToken)
    {
        return await _context.MedicalReports
            .Include(r => r.Patient)
            .Select(r => new ReportDto(r.Id, r.PatientId, "Medical Report", r.Patient.Name, DateTime.UtcNow.ToString("yyyy-MM-dd"), "General", r.IsFinalized ? "Finalized" : "Pending", r.IsFinalized))
            .ToListAsync(cancellationToken);
    }
}
