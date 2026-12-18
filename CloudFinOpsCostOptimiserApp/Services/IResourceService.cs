using CloudFinOpsCostOptimiserApp.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace CloudFinOpsCostOptimiserApp.Services
{
    public interface IResourceService
    {
        Resource GetResourceById(int resourceId);                    // throws RecordNotFoundException
        List<Resource> GetAllResources();
        int RegisterResource(Resource resource);                     // FR1

        Tag GetTagById(int tagId);                                   // throws RecordNotFoundException
        List<Tag> GetAllTags();
        int CreateTag(Tag tag);                                      // FR1
        void TagResource(int resourceId, int tagId);                 // FR1 / many-to-many
        List<Tag> GetTagsForResource(int resourceId);
        int? GetTeamIdForResource(int resourceId);                   // FR3: null means Unallocated
    }
}
