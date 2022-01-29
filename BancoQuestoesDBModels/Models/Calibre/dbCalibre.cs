using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<annotations>(entity =>
            {
                entity.HasIndex(e => new { e.book, e.user_type, e.user, e.format, e.annot_type, e.annot_id }, "IX_annotations_book_user_type_user_format_annot_type_annot_id")
                    .IsUnique();

                entity.HasIndex(e => e.book, "annot_idx");

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.annot_data).IsRequired();

                entity.Property(e => e.annot_id).IsRequired();

                entity.Property(e => e.annot_type).IsRequired();

                entity.Property(e => e.format).IsRequired();

                entity.Property(e => e.searchable_text)
                    .IsRequired()
                    .HasDefaultValueSql("\"\"");

                entity.Property(e => e.user).IsRequired();

                entity.Property(e => e.user_type).IsRequired();
            });

            modelBuilder.Entity<annotations_dirtied>(entity =>
            {
                entity.HasIndex(e => e.book, "IX_annotations_dirtied_book")
                    .IsUnique();

                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<annotations_fts>(entity =>
            {
                entity.HasNoKey();
            });

            modelBuilder.Entity<annotations_fts_config>(entity =>
            {
                entity.HasKey(e => e.k);
            });

            modelBuilder.Entity<annotations_fts_data>(entity =>
            {
                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<annotations_fts_docsize>(entity =>
            {
                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<annotations_fts_idx>(entity =>
            {
                entity.HasKey(e => new { e.segid, e.term });
            });

            modelBuilder.Entity<annotations_fts_stemmed>(entity =>
            {
                entity.HasNoKey();
            });

            modelBuilder.Entity<annotations_fts_stemmed_config>(entity =>
            {
                entity.HasKey(e => e.k);
            });

            modelBuilder.Entity<annotations_fts_stemmed_data>(entity =>
            {
                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<annotations_fts_stemmed_docsize>(entity =>
            {
                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<annotations_fts_stemmed_idx>(entity =>
            {
                entity.HasKey(e => new { e.segid, e.term });
            });

            modelBuilder.Entity<authors>(entity =>
            {
                entity.HasIndex(e => e.name, "IX_authors_name")
                    .IsUnique();

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.link)
                    .IsRequired()
                    .HasDefaultValueSql("\"\"");

                entity.Property(e => e.name).IsRequired();
            });

            modelBuilder.Entity<books>(entity =>
            {
                entity.HasIndex(e => e.author_sort, "authors_idx");

                entity.HasIndex(e => e.sort, "books_idx");

                entity.Property(e => e.flags).HasDefaultValueSql("1");

                entity.Property(e => e.has_cover)
                    .HasColumnType("BOOL")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.isbn).HasDefaultValueSql("\"\"");

                entity.Property(e => e.last_modified)
                    .IsRequired()
                    .HasColumnType("TIMESTAMP")
                    .HasDefaultValueSql("\"2000-01-01 00:00:00+00:00\"");

                entity.Property(e => e.lccn).HasDefaultValueSql("\"\"");

                entity.Property(e => e.path)
                    .IsRequired()
                    .HasDefaultValueSql("\"\"");

                entity.Property(e => e.pubdate)
                    .HasColumnType("TIMESTAMP")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.series_index).HasDefaultValueSql("1.0");

                entity.Property(e => e.timestamp)
                    .HasColumnType("TIMESTAMP")
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.title)
                    .IsRequired()
                    .HasDefaultValueSql("'Unknown'");
            });

            modelBuilder.Entity<books_authors_link>(entity =>
            {
                entity.HasIndex(e => new { e.book, e.author }, "IX_books_authors_link_book_author")
                    .IsUnique();

                entity.HasIndex(e => e.author, "books_authors_link_aidx");

                entity.HasIndex(e => e.book, "books_authors_link_bidx");

                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<books_custom_column_1_link>(entity =>
            {
                entity.HasIndex(e => new { e.book, e.value }, "IX_books_custom_column_1_link_book_value")
                    .IsUnique();

                entity.HasIndex(e => e.value, "books_custom_column_1_link_aidx");

                entity.HasIndex(e => e.book, "books_custom_column_1_link_bidx");
            });

            modelBuilder.Entity<books_languages_link>(entity =>
            {
                entity.HasIndex(e => new { e.book, e.lang_code }, "IX_books_languages_link_book_lang_code")
                    .IsUnique();

                entity.HasIndex(e => e.lang_code, "books_languages_link_aidx");

                entity.HasIndex(e => e.book, "books_languages_link_bidx");

                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<books_plugin_data>(entity =>
            {
                entity.HasIndex(e => new { e.book, e.name }, "IX_books_plugin_data_book_name")
                    .IsUnique();

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.name).IsRequired();

                entity.Property(e => e.val).IsRequired();
            });

            modelBuilder.Entity<books_publishers_link>(entity =>
            {
                entity.HasIndex(e => e.book, "IX_books_publishers_link_book")
                    .IsUnique();

                entity.HasIndex(e => e.publisher, "books_publishers_link_aidx");

                entity.HasIndex(e => e.book, "books_publishers_link_bidx");

                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<books_ratings_link>(entity =>
            {
                entity.HasIndex(e => new { e.book, e.rating }, "IX_books_ratings_link_book_rating")
                    .IsUnique();

                entity.HasIndex(e => e.rating, "books_ratings_link_aidx");

                entity.HasIndex(e => e.book, "books_ratings_link_bidx");

                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<books_series_link>(entity =>
            {
                entity.HasIndex(e => e.book, "IX_books_series_link_book")
                    .IsUnique();

                entity.HasIndex(e => e.series, "books_series_link_aidx");

                entity.HasIndex(e => e.book, "books_series_link_bidx");

                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<books_tags_link>(entity =>
            {
                entity.HasIndex(e => new { e.book, e.tag }, "IX_books_tags_link_book_tag")
                    .IsUnique();

                entity.HasIndex(e => e.tag, "books_tags_link_aidx");

                entity.HasIndex(e => e.book, "books_tags_link_bidx");

                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<comments>(entity =>
            {
                entity.HasIndex(e => e.book, "IX_comments_book")
                    .IsUnique();

                entity.HasIndex(e => e.book, "comments_idx");

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.text).IsRequired();
            });

            modelBuilder.Entity<conversion_options>(entity =>
            {
                entity.HasIndex(e => new { e.format, e.book }, "IX_conversion_options_format_book")
                    .IsUnique();

                entity.HasIndex(e => e.format, "conversion_options_idx_a");

                entity.HasIndex(e => e.book, "conversion_options_idx_b");

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.data).IsRequired();

                entity.Property(e => e.format).IsRequired();
            });

            modelBuilder.Entity<custom_column_1>(entity =>
            {
                entity.HasIndex(e => e.value, "IX_custom_column_1_value")
                    .IsUnique();

                entity.HasIndex(e => e.value, "custom_column_1_idx");

                entity.Property(e => e.value).IsRequired();
            });

            modelBuilder.Entity<custom_columns>(entity =>
            {
                entity.HasIndex(e => e.label, "IX_custom_columns_label")
                    .IsUnique();

                entity.HasIndex(e => e.label, "custom_columns_idx");

                entity.Property(e => e.datatype).IsRequired();

                entity.Property(e => e.display)
                    .IsRequired()
                    .HasDefaultValueSql("\"{}\"");

                entity.Property(e => e.editable)
                    .IsRequired()
                    .HasColumnType("BOOL")
                    .HasDefaultValueSql("1");

                entity.Property(e => e.is_multiple)
                    .IsRequired()
                    .HasColumnType("BOOL")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.label).IsRequired();

                entity.Property(e => e.mark_for_delete)
                    .IsRequired()
                    .HasColumnType("BOOL")
                    .HasDefaultValueSql("0");

                entity.Property(e => e.name).IsRequired();

                entity.Property(e => e.normalized)
                    .IsRequired()
                    .HasColumnType("BOOL");
            });

            modelBuilder.Entity<data>(entity =>
            {
                entity.HasIndex(e => new { e.book, e.format }, "IX_data_book_format")
                    .IsUnique();

                entity.HasIndex(e => e.book, "data_idx");

                entity.HasIndex(e => e.format, "formats_idx");

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.format).IsRequired();

                entity.Property(e => e.name).IsRequired();
            });

            modelBuilder.Entity<feeds>(entity =>
            {
                entity.HasIndex(e => e.title, "IX_feeds_title")
                    .IsUnique();

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.script).IsRequired();

                entity.Property(e => e.title).IsRequired();
            });

            modelBuilder.Entity<identifiers>(entity =>
            {
                entity.HasIndex(e => new { e.book, e.type }, "IX_identifiers_book_type")
                    .IsUnique();

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.type)
                    .IsRequired()
                    .HasDefaultValueSql("\"isbn\"");

                entity.Property(e => e.val).IsRequired();
            });

            modelBuilder.Entity<languages>(entity =>
            {
                entity.HasIndex(e => e.lang_code, "IX_languages_lang_code")
                    .IsUnique();

                entity.HasIndex(e => e.lang_code, "languages_idx");

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.lang_code).IsRequired();
            });

            modelBuilder.Entity<last_read_positions>(entity =>
            {
                entity.HasIndex(e => new { e.user, e.device, e.book, e.format }, "IX_last_read_positions_user_device_book_format")
                    .IsUnique();

                entity.HasIndex(e => e.book, "lrp_idx");

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.cfi).IsRequired();

                entity.Property(e => e.device).IsRequired();

                entity.Property(e => e.format).IsRequired();

                entity.Property(e => e.user).IsRequired();
            });

            modelBuilder.Entity<library_id>(entity =>
            {
                entity.HasIndex(e => e.uuid, "IX_library_id_uuid")
                    .IsUnique();

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.uuid).IsRequired();
            });

            modelBuilder.Entity<meta>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("meta");

                entity.Property(e => e.pubdate).HasColumnType("TIMESTAMP");

                entity.Property(e => e.timestamp).HasColumnType("TIMESTAMP");
            });

            modelBuilder.Entity<metadata_dirtied>(entity =>
            {
                entity.HasIndex(e => e.book, "IX_metadata_dirtied_book")
                    .IsUnique();

                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<preferences>(entity =>
            {
                entity.HasIndex(e => e.key, "IX_preferences_key")
                    .IsUnique();

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.key).IsRequired();

                entity.Property(e => e.val).IsRequired();
            });

            modelBuilder.Entity<publishers>(entity =>
            {
                entity.HasIndex(e => e.name, "IX_publishers_name")
                    .IsUnique();

                entity.HasIndex(e => e.name, "publishers_idx");

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.name).IsRequired();
            });

            modelBuilder.Entity<ratings>(entity =>
            {
                entity.HasIndex(e => e.rating, "IX_ratings_rating")
                    .IsUnique();

                entity.Property(e => e.id).ValueGeneratedNever();
            });

            modelBuilder.Entity<series>(entity =>
            {
                entity.HasIndex(e => e.name, "IX_series_name")
                    .IsUnique();

                entity.HasIndex(e => e.name, "series_idx");

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.name).IsRequired();
            });

            modelBuilder.Entity<tag_browser_authors>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tag_browser_authors");
            });

            modelBuilder.Entity<tag_browser_custom_column_1>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tag_browser_custom_column_1");
            });

            modelBuilder.Entity<tag_browser_filtered_authors>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tag_browser_filtered_authors");
            });

            modelBuilder.Entity<tag_browser_filtered_custom_column_1>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tag_browser_filtered_custom_column_1");
            });

            modelBuilder.Entity<tag_browser_filtered_publishers>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tag_browser_filtered_publishers");
            });

            modelBuilder.Entity<tag_browser_filtered_ratings>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tag_browser_filtered_ratings");
            });

            modelBuilder.Entity<tag_browser_filtered_series>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tag_browser_filtered_series");
            });

            modelBuilder.Entity<tag_browser_filtered_tags>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tag_browser_filtered_tags");
            });

            modelBuilder.Entity<tag_browser_publishers>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tag_browser_publishers");
            });

            modelBuilder.Entity<tag_browser_ratings>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tag_browser_ratings");
            });

            modelBuilder.Entity<tag_browser_series>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tag_browser_series");
            });

            modelBuilder.Entity<tag_browser_tags>(entity =>
            {
                entity.HasNoKey();

                entity.ToView("tag_browser_tags");
            });

            modelBuilder.Entity<tags>(entity =>
            {
                entity.HasIndex(e => e.name, "IX_tags_name")
                    .IsUnique();

                entity.HasIndex(e => e.name, "tags_idx");

                entity.Property(e => e.id).ValueGeneratedNever();

                entity.Property(e => e.name).IsRequired();
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
