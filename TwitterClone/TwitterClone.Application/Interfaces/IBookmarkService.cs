using System;
using System.Collections.Generic;
using System.Text;
using TwitterClone.Application.Dtos;

namespace TwitterClone.Application.Interfaces
{
    public interface IBookmarkService
    {
        BookmarkDto? GetBookmarkById(Guid id);
        List<BookmarkDto> GetAllBookmarks(Guid? userId);
        BookmarkDto CreateBookmark(CreateBookmarkDto dto);
        bool DeleteBookmark(Guid id);
    }   
}
