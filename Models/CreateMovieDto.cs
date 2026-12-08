namespace BlazorWebAppMovieAPI.Models
{
    //public class CreateMovieDto
    //{
    //}

    public record CreateMovieDto(
        string Title, 
        int Year,  
        string Genre, 
        int Duration, 
        string Synopsis, 
        string Language,
        decimal Budget
    );
}
