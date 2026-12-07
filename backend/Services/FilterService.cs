using Microsoft.EntityFrameworkCore;
using PromoCatcher.Data;
using PromoCatcher.Models;

namespace PromoCatcher.Services;

public class FilterService{
    private readonly ApplicationDbContext _context;

    public FilterService(ApplicationDbContext context){
        _context = context;
    }

    //C
    public Tags? CreateTag(string[] tag, int filterId){
        var tags = new Tags{
            Tag = tag,
            FilterId = filterId
        };

        _context.Tags.Add(tags);
        _context.SaveChanges();

        return tags;
    }
    
    public Filter? CreateFilter(string name, int userId){
        var filter = new Filter{
            Name = name,
            UserId = userId
        };

        _context.Filters.Add(filter);
        _context.SaveChanges();

        return filter;
    }
    //R
    public Filter? GetFilterById(int filterId){
        return _context.Filters.FirstOrDefault(f => f.Id == filterId);
    }

    public IEnumerable<Tags> GetTagsByFilterId(int filterId){
        return _context.Tags
            .Where(t => t.FilterId == filterId)
            .ToList();
    }

    //U
    public Filter? UpdateFilter(int filterId, string name){
        var filter = _context.Filters.FirstOrDefault(f => f.Id == filterId);
        if(filter == null) return null;

        filter.Name = name;
        _context.SaveChanges();

        return filter;
    }

    public Tags? UpdateTags(int tagId, string[] tag){
        var tags = _context.Tags.FirstOrDefault(t => t.Id == tagId);
        if(tags == null) return null;

        tags.Tag = tag;
        _context.SaveChanges();

        return tags;
    }   

    //D
    public bool DeleteFilter(int filterId){
        var filter = _context.Filters.FirstOrDefault(f => f.Id == filterId);
        if(filter == null) return false;

        _context.Filters.Remove(filter);
        _context.SaveChanges();

        return true;
    }

    public bool DeleteTags(int tagId){
        var tags = _context.Tags.FirstOrDefault(t => t.Id == tagId);
        if(tags == null) return false;

        _context.Tags.Remove(tags);
        _context.SaveChanges();

        return true;
    }

    //L
    public IEnumerable<Filter> ListFilters(int userId){
        return _context.Filters.Where(f => f.UserId == userId).Include(f => f.Tags).ToList();
    }

    public IEnumerable<Tags> ListTags(){
        return _context.Tags.ToList();
    }
}

