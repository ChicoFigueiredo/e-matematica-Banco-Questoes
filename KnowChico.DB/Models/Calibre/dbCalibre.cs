using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace KnowChico.DB.Calibre
{
    public partial class dbCalibre : DbContext
    {
        public dbCalibre()
        {
        }

        public dbCalibre(DbContextOptions<dbCalibre> options)
            : base(options)
        {
        }

        public virtual DbSet<annotations> annotations { get; set; }
        public virtual DbSet<annotations_dirtied> annotations_dirtied { get; set; }
        public virtual DbSet<annotations_fts> annotations_fts { get; set; }
        public virtual DbSet<annotations_fts_config> annotations_fts_config { get; set; }
        public virtual DbSet<annotations_fts_data> annotations_fts_data { get; set; }
        public virtual DbSet<annotations_fts_docsize> annotations_fts_docsize { get; set; }
        public virtual DbSet<annotations_fts_idx> annotations_fts_idx { get; set; }
        public virtual DbSet<annotations_fts_stemmed> annotations_fts_stemmed { get; set; }
        public virtual DbSet<annotations_fts_stemmed_config> annotations_fts_stemmed_config { get; set; }
        public virtual DbSet<annotations_fts_stemmed_data> annotations_fts_stemmed_data { get; set; }
        public virtual DbSet<annotations_fts_stemmed_docsize> annotations_fts_stemmed_docsize { get; set; }
        public virtual DbSet<annotations_fts_stemmed_idx> annotations_fts_stemmed_idx { get; set; }
        public virtual DbSet<authors> authors { get; set; }
        public virtual DbSet<books> books { get; set; }
        public virtual DbSet<books_authors_link> books_authors_link { get; set; }
        public virtual DbSet<books_custom_column_1_link> books_custom_column_1_link { get; set; }
        public virtual DbSet<books_languages_link> books_languages_link { get; set; }
        public virtual DbSet<books_plugin_data> books_plugin_data { get; set; }
        public virtual DbSet<books_publishers_link> books_publishers_link { get; set; }
        public virtual DbSet<books_ratings_link> books_ratings_link { get; set; }
        public virtual DbSet<books_series_link> books_series_link { get; set; }
        public virtual DbSet<books_tags_link> books_tags_link { get; set; }
        public virtual DbSet<comments> comments { get; set; }
        public virtual DbSet<conversion_options> conversion_options { get; set; }
        public virtual DbSet<custom_column_1> custom_column_1 { get; set; }
        public virtual DbSet<custom_columns> custom_columns { get; set; }
        public virtual DbSet<data> data { get; set; }
        public virtual DbSet<feeds> feeds { get; set; }
        public virtual DbSet<identifiers> identifiers { get; set; }
        public virtual DbSet<languages> languages { get; set; }
        public virtual DbSet<last_read_positions> last_read_positions { get; set; }
        public virtual DbSet<library_id> library_id { get; set; }
        public virtual DbSet<meta> meta { get; set; }
        public virtual DbSet<metadata_dirtied> metadata_dirtied { get; set; }
        public virtual DbSet<preferences> preferences { get; set; }
        public virtual DbSet<publishers> publishers { get; set; }
        public virtual DbSet<ratings> ratings { get; set; }
        public virtual DbSet<series> series { get; set; }
        public virtual DbSet<tag_browser_authors> tag_browser_authors { get; set; }
        public virtual DbSet<tag_browser_custom_column_1> tag_browser_custom_column_1 { get; set; }
        public virtual DbSet<tag_browser_filtered_authors> tag_browser_filtered_authors { get; set; }
        public virtual DbSet<tag_browser_filtered_custom_column_1> tag_browser_filtered_custom_column_1 { get; set; }
        public virtual DbSet<tag_browser_filtered_publishers> tag_browser_filtered_publishers { get; set; }
        public virtual DbSet<tag_browser_filtered_ratings> tag_browser_filtered_ratings { get; set; }
        public virtual DbSet<tag_browser_filtered_series> tag_browser_filtered_series { get; set; }
        public virtual DbSet<tag_browser_filtered_tags> tag_browser_filtered_tags { get; set; }
        public virtual DbSet<tag_browser_publishers> tag_browser_publishers { get; set; }
        public virtual DbSet<tag_browser_ratings> tag_browser_ratings { get; set; }
        public virtual DbSet<tag_browser_series> tag_browser_series { get; set; }
        public virtual DbSet<tag_browser_tags> tag_browser_tags { get; set; }
        public virtual DbSet<tags> tags { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                // optionsBuilder.UseSqlite("DataSource=T:\\Livros\\metadata.db");
            }
        }


        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
