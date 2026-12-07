
using Microsoft.EntityFrameworkCore;
using PromoCatcher.Data;
using PromoCatcher.Models;

namespace PromoCatcher.Services;
public class MessageFilterService{
    private readonly ApplicationDbContext _context;

    public MessageFilterService(ApplicationDbContext context){
        _context = context;
    }

    public async Task<List<object>> FilterMessage(string message){
        var filters = await _context.Filters.Include(f => f.Tags).ToListAsync();
        var results = new List<object>();
        foreach (var filter in filters){
            var foundTags = new List<string[]>();
            foreach(var tag in filter.Tags){
                bool found = tag.Tag.All(value => message.Contains(value,StringComparison.OrdinalIgnoreCase));
                if (found) foundTags.Add(tag.Tag);
            }

            if(foundTags.Count > 0){
                results.Add(new{
                        FilterName = filter.Name,
                        FoundTags = foundTags
                    });
            }
        }

        return results;
    }
}
