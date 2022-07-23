using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

#nullable disable

namespace KnowChico.DB.Calibre
{
    public partial class dbCalibre : DbContext
    {

        public string dbCalibrePath { get; set; }

        public dbCalibre(string databasefilePath) : base((new DbContextOptionsBuilder<dbCalibre>()).UseLazyLoadingProxies().UseSqlite(@$"DataSource={databasefilePath};").Options) {
            FileInfo fi = new(databasefilePath);
            dbCalibrePath = fi.DirectoryName;
            /*this.Database.EnsureCreated();*/
        }

        public dbCalibre(DbContextOptions<dbCalibre> options): base(options)
        {
            string fileName = this.Database.GetDbConnection().ConnectionString.Replace("DataSource=", "", StringComparison.InvariantCultureIgnoreCase).Replace("Data Source=", "", StringComparison.InvariantCultureIgnoreCase).Trim();
            FileInfo fi = new(fileName);
            dbCalibrePath = fi.DirectoryName;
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

                entity.HasMany(b => b.Authors)
                      .WithMany(a => a.Books)
                      .UsingEntity<books_authors_link>(
                            j => j.HasOne(ab => ab.Author).WithMany(a => a.BookAuthors).HasForeignKey(ab => ab.author),
                            j => j.HasOne(ab => ab.Book).WithMany(a => a.BookAuthors).HasForeignKey(ab => ab.book),
                            j => { j.HasKey(u => new { u.author, u.book }); }
                        );

                entity.HasMany(b => b.Tags)
                      .WithMany(t => t.Books)
                      .UsingEntity<books_tags_link>(
                            j => j.HasOne(tb => tb.Tag).WithMany(t => t.BookTags).HasForeignKey(tb => tb.tag),
                            j => j.HasOne(tb => tb.Book).WithMany(t => t.BookTags).HasForeignKey(tb => tb.book),
                            j => { j.HasKey(u => new { u.tag, u.book }); }
                        );

                entity.HasMany(b => b.Publishers)
                      .WithMany(p => p.Books)
                      .UsingEntity<books_publishers_link>(
                            j => j.HasOne(pb => pb.Publisher).WithMany(p => p.BookPublishers).HasForeignKey(pb => pb.publisher),
                            j => j.HasOne(pb => pb.Book).WithMany(p => p.BookPublishers).HasForeignKey(pb => pb.book),
                            j => { j.HasKey(u => new { u.publisher, u.book }); }
                        );

                entity.HasMany(b => b.Datas)
                      .WithOne(d => d.Book)
                      .HasForeignKey(p => p.book);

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
    }
}