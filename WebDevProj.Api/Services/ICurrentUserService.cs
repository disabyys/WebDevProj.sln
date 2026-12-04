namespace WebDevProj.Api.Services;

public interface ICurrentUserService
{
    int GetUserId();

    bool IsAdmin();
}

