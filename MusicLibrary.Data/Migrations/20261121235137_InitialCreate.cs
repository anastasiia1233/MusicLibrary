using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MusicLibrary.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Artists",
                columns: table => new
                {
                    ArtistId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ArtistPopularity = table.Column<int>(type: "int", nullable: true),
                    Followers = table.Column<long>(type: "bigint", nullable: true),
                    Genres = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrackId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrackNamePrev = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Artists", x => x.ArtistId);
                });

            migrationBuilder.CreateTable(
                name: "Albums",
                columns: table => new
                {
                    AlbumId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AlbumType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArtistId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    AvailableMarkets = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalUrls = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Href = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Images = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReleaseDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReleaseDatePrecision = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalTracks = table.Column<int>(type: "int", nullable: true),
                    TrackId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrackNamePrev = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Albums", x => x.AlbumId);
                    table.ForeignKey(
                        name: "FK_Albums_Artists_ArtistId",
                        column: x => x.ArtistId,
                        principalTable: "Artists",
                        principalColumn: "ArtistId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Tracks",
                columns: table => new
                {
                    TrackId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Acousticness = table.Column<double>(type: "float", nullable: true),
                    AlbumId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AnalysisUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArtistsId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AvailableMarkets = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Danceability = table.Column<double>(type: "float", nullable: true),
                    DiscNumber = table.Column<int>(type: "int", nullable: true),
                    DurationMs = table.Column<int>(type: "int", nullable: true),
                    Energy = table.Column<double>(type: "float", nullable: true),
                    Href = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Instrumentalness = table.Column<double>(type: "float", nullable: true),
                    Key = table.Column<int>(type: "int", nullable: true),
                    Liveness = table.Column<double>(type: "float", nullable: true),
                    Loudness = table.Column<double>(type: "float", nullable: true),
                    Lyrics = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mode = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Playlist = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Popularity = table.Column<int>(type: "int", nullable: true),
                    PreviewUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Speechiness = table.Column<double>(type: "float", nullable: true),
                    Tempo = table.Column<double>(type: "float", nullable: true),
                    TimeSignature = table.Column<int>(type: "int", nullable: true),
                    TrackHref = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrackNamePrev = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrackNumber = table.Column<int>(type: "int", nullable: true),
                    Uri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Valence = table.Column<double>(type: "float", nullable: true),
                    Type = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tracks", x => x.TrackId);
                    table.ForeignKey(
                        name: "FK_Tracks_Albums_AlbumId",
                        column: x => x.AlbumId,
                        principalTable: "Albums",
                        principalColumn: "AlbumId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AudioFeatures",
                columns: table => new
                {
                    TrackId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Chroma_1 = table.Column<double>(type: "float", nullable: true),
                    Chroma_10 = table.Column<double>(type: "float", nullable: true),
                    Chroma_11 = table.Column<double>(type: "float", nullable: true),
                    Chroma_12 = table.Column<double>(type: "float", nullable: true),
                    Chroma_2 = table.Column<double>(type: "float", nullable: true),
                    Chroma_3 = table.Column<double>(type: "float", nullable: true),
                    Chroma_4 = table.Column<double>(type: "float", nullable: true),
                    Chroma_5 = table.Column<double>(type: "float", nullable: true),
                    Chroma_6 = table.Column<double>(type: "float", nullable: true),
                    Chroma_7 = table.Column<double>(type: "float", nullable: true),
                    Chroma_8 = table.Column<double>(type: "float", nullable: true),
                    Chroma_9 = table.Column<double>(type: "float", nullable: true),
                    MEL_1 = table.Column<double>(type: "float", nullable: true),
                    MEL_10 = table.Column<double>(type: "float", nullable: true),
                    MEL_100 = table.Column<double>(type: "float", nullable: true),
                    MEL_101 = table.Column<double>(type: "float", nullable: true),
                    MEL_102 = table.Column<double>(type: "float", nullable: true),
                    MEL_103 = table.Column<double>(type: "float", nullable: true),
                    MEL_104 = table.Column<double>(type: "float", nullable: true),
                    MEL_105 = table.Column<double>(type: "float", nullable: true),
                    MEL_106 = table.Column<double>(type: "float", nullable: true),
                    MEL_107 = table.Column<double>(type: "float", nullable: true),
                    MEL_108 = table.Column<double>(type: "float", nullable: true),
                    MEL_109 = table.Column<double>(type: "float", nullable: true),
                    MEL_11 = table.Column<double>(type: "float", nullable: true),
                    MEL_110 = table.Column<double>(type: "float", nullable: true),
                    MEL_111 = table.Column<double>(type: "float", nullable: true),
                    MEL_112 = table.Column<double>(type: "float", nullable: true),
                    MEL_113 = table.Column<double>(type: "float", nullable: true),
                    MEL_114 = table.Column<double>(type: "float", nullable: true),
                    MEL_115 = table.Column<double>(type: "float", nullable: true),
                    MEL_116 = table.Column<double>(type: "float", nullable: true),
                    MEL_117 = table.Column<double>(type: "float", nullable: true),
                    MEL_118 = table.Column<double>(type: "float", nullable: true),
                    MEL_119 = table.Column<double>(type: "float", nullable: true),
                    MEL_12 = table.Column<double>(type: "float", nullable: true),
                    MEL_120 = table.Column<double>(type: "float", nullable: true),
                    MEL_121 = table.Column<double>(type: "float", nullable: true),
                    MEL_122 = table.Column<double>(type: "float", nullable: true),
                    MEL_123 = table.Column<double>(type: "float", nullable: true),
                    MEL_124 = table.Column<double>(type: "float", nullable: true),
                    MEL_125 = table.Column<double>(type: "float", nullable: true),
                    MEL_126 = table.Column<double>(type: "float", nullable: true),
                    MEL_127 = table.Column<double>(type: "float", nullable: true),
                    MEL_128 = table.Column<double>(type: "float", nullable: true),
                    MEL_13 = table.Column<double>(type: "float", nullable: true),
                    MEL_14 = table.Column<double>(type: "float", nullable: true),
                    MEL_15 = table.Column<double>(type: "float", nullable: true),
                    MEL_16 = table.Column<double>(type: "float", nullable: true),
                    MEL_17 = table.Column<double>(type: "float", nullable: true),
                    MEL_18 = table.Column<double>(type: "float", nullable: true),
                    MEL_19 = table.Column<double>(type: "float", nullable: true),
                    MEL_2 = table.Column<double>(type: "float", nullable: true),
                    MEL_20 = table.Column<double>(type: "float", nullable: true),
                    MEL_21 = table.Column<double>(type: "float", nullable: true),
                    MEL_22 = table.Column<double>(type: "float", nullable: true),
                    MEL_23 = table.Column<double>(type: "float", nullable: true),
                    MEL_24 = table.Column<double>(type: "float", nullable: true),
                    MEL_25 = table.Column<double>(type: "float", nullable: true),
                    MEL_26 = table.Column<double>(type: "float", nullable: true),
                    MEL_27 = table.Column<double>(type: "float", nullable: true),
                    MEL_28 = table.Column<double>(type: "float", nullable: true),
                    MEL_29 = table.Column<double>(type: "float", nullable: true),
                    MEL_3 = table.Column<double>(type: "float", nullable: true),
                    MEL_30 = table.Column<double>(type: "float", nullable: true),
                    MEL_31 = table.Column<double>(type: "float", nullable: true),
                    MEL_32 = table.Column<double>(type: "float", nullable: true),
                    MEL_33 = table.Column<double>(type: "float", nullable: true),
                    MEL_34 = table.Column<double>(type: "float", nullable: true),
                    MEL_35 = table.Column<double>(type: "float", nullable: true),
                    MEL_36 = table.Column<double>(type: "float", nullable: true),
                    MEL_37 = table.Column<double>(type: "float", nullable: true),
                    MEL_38 = table.Column<double>(type: "float", nullable: true),
                    MEL_39 = table.Column<double>(type: "float", nullable: true),
                    MEL_4 = table.Column<double>(type: "float", nullable: true),
                    MEL_40 = table.Column<double>(type: "float", nullable: true),
                    MEL_41 = table.Column<double>(type: "float", nullable: true),
                    MEL_42 = table.Column<double>(type: "float", nullable: true),
                    MEL_43 = table.Column<double>(type: "float", nullable: true),
                    MEL_44 = table.Column<double>(type: "float", nullable: true),
                    MEL_45 = table.Column<double>(type: "float", nullable: true),
                    MEL_46 = table.Column<double>(type: "float", nullable: true),
                    MEL_47 = table.Column<double>(type: "float", nullable: true),
                    MEL_48 = table.Column<double>(type: "float", nullable: true),
                    MEL_49 = table.Column<double>(type: "float", nullable: true),
                    MEL_5 = table.Column<double>(type: "float", nullable: true),
                    MEL_50 = table.Column<double>(type: "float", nullable: true),
                    MEL_51 = table.Column<double>(type: "float", nullable: true),
                    MEL_52 = table.Column<double>(type: "float", nullable: true),
                    MEL_53 = table.Column<double>(type: "float", nullable: true),
                    MEL_54 = table.Column<double>(type: "float", nullable: true),
                    MEL_55 = table.Column<double>(type: "float", nullable: true),
                    MEL_56 = table.Column<double>(type: "float", nullable: true),
                    MEL_57 = table.Column<double>(type: "float", nullable: true),
                    MEL_58 = table.Column<double>(type: "float", nullable: true),
                    MEL_59 = table.Column<double>(type: "float", nullable: true),
                    MEL_6 = table.Column<double>(type: "float", nullable: true),
                    MEL_60 = table.Column<double>(type: "float", nullable: true),
                    MEL_61 = table.Column<double>(type: "float", nullable: true),
                    MEL_62 = table.Column<double>(type: "float", nullable: true),
                    MEL_63 = table.Column<double>(type: "float", nullable: true),
                    MEL_64 = table.Column<double>(type: "float", nullable: true),
                    MEL_65 = table.Column<double>(type: "float", nullable: true),
                    MEL_66 = table.Column<double>(type: "float", nullable: true),
                    MEL_67 = table.Column<double>(type: "float", nullable: true),
                    MEL_68 = table.Column<double>(type: "float", nullable: true),
                    MEL_69 = table.Column<double>(type: "float", nullable: true),
                    MEL_7 = table.Column<double>(type: "float", nullable: true),
                    MEL_70 = table.Column<double>(type: "float", nullable: true),
                    MEL_71 = table.Column<double>(type: "float", nullable: true),
                    MEL_72 = table.Column<double>(type: "float", nullable: true),
                    MEL_73 = table.Column<double>(type: "float", nullable: true),
                    MEL_74 = table.Column<double>(type: "float", nullable: true),
                    MEL_75 = table.Column<double>(type: "float", nullable: true),
                    MEL_76 = table.Column<double>(type: "float", nullable: true),
                    MEL_77 = table.Column<double>(type: "float", nullable: true),
                    MEL_78 = table.Column<double>(type: "float", nullable: true),
                    MEL_79 = table.Column<double>(type: "float", nullable: true),
                    MEL_8 = table.Column<double>(type: "float", nullable: true),
                    MEL_80 = table.Column<double>(type: "float", nullable: true),
                    MEL_81 = table.Column<double>(type: "float", nullable: true),
                    MEL_82 = table.Column<double>(type: "float", nullable: true),
                    MEL_83 = table.Column<double>(type: "float", nullable: true),
                    MEL_84 = table.Column<double>(type: "float", nullable: true),
                    MEL_85 = table.Column<double>(type: "float", nullable: true),
                    MEL_86 = table.Column<double>(type: "float", nullable: true),
                    MEL_87 = table.Column<double>(type: "float", nullable: true),
                    MEL_88 = table.Column<double>(type: "float", nullable: true),
                    MEL_89 = table.Column<double>(type: "float", nullable: true),
                    MEL_9 = table.Column<double>(type: "float", nullable: true),
                    MEL_90 = table.Column<double>(type: "float", nullable: true),
                    MEL_91 = table.Column<double>(type: "float", nullable: true),
                    MEL_92 = table.Column<double>(type: "float", nullable: true),
                    MEL_93 = table.Column<double>(type: "float", nullable: true),
                    MEL_94 = table.Column<double>(type: "float", nullable: true),
                    MEL_95 = table.Column<double>(type: "float", nullable: true),
                    MEL_96 = table.Column<double>(type: "float", nullable: true),
                    MEL_97 = table.Column<double>(type: "float", nullable: true),
                    MEL_98 = table.Column<double>(type: "float", nullable: true),
                    MEL_99 = table.Column<double>(type: "float", nullable: true),
                    MFCC_1 = table.Column<double>(type: "float", nullable: true),
                    MFCC_10 = table.Column<double>(type: "float", nullable: true),
                    MFCC_11 = table.Column<double>(type: "float", nullable: true),
                    MFCC_12 = table.Column<double>(type: "float", nullable: true),
                    MFCC_13 = table.Column<double>(type: "float", nullable: true),
                    MFCC_14 = table.Column<double>(type: "float", nullable: true),
                    MFCC_15 = table.Column<double>(type: "float", nullable: true),
                    MFCC_16 = table.Column<double>(type: "float", nullable: true),
                    MFCC_17 = table.Column<double>(type: "float", nullable: true),
                    MFCC_18 = table.Column<double>(type: "float", nullable: true),
                    MFCC_19 = table.Column<double>(type: "float", nullable: true),
                    MFCC_2 = table.Column<double>(type: "float", nullable: true),
                    MFCC_20 = table.Column<double>(type: "float", nullable: true),
                    MFCC_21 = table.Column<double>(type: "float", nullable: true),
                    MFCC_22 = table.Column<double>(type: "float", nullable: true),
                    MFCC_23 = table.Column<double>(type: "float", nullable: true),
                    MFCC_24 = table.Column<double>(type: "float", nullable: true),
                    MFCC_25 = table.Column<double>(type: "float", nullable: true),
                    MFCC_26 = table.Column<double>(type: "float", nullable: true),
                    MFCC_27 = table.Column<double>(type: "float", nullable: true),
                    MFCC_28 = table.Column<double>(type: "float", nullable: true),
                    MFCC_29 = table.Column<double>(type: "float", nullable: true),
                    MFCC_3 = table.Column<double>(type: "float", nullable: true),
                    MFCC_30 = table.Column<double>(type: "float", nullable: true),
                    MFCC_31 = table.Column<double>(type: "float", nullable: true),
                    MFCC_32 = table.Column<double>(type: "float", nullable: true),
                    MFCC_33 = table.Column<double>(type: "float", nullable: true),
                    MFCC_34 = table.Column<double>(type: "float", nullable: true),
                    MFCC_35 = table.Column<double>(type: "float", nullable: true),
                    MFCC_36 = table.Column<double>(type: "float", nullable: true),
                    MFCC_37 = table.Column<double>(type: "float", nullable: true),
                    MFCC_38 = table.Column<double>(type: "float", nullable: true),
                    MFCC_39 = table.Column<double>(type: "float", nullable: true),
                    MFCC_4 = table.Column<double>(type: "float", nullable: true),
                    MFCC_40 = table.Column<double>(type: "float", nullable: true),
                    MFCC_41 = table.Column<double>(type: "float", nullable: true),
                    MFCC_42 = table.Column<double>(type: "float", nullable: true),
                    MFCC_43 = table.Column<double>(type: "float", nullable: true),
                    MFCC_44 = table.Column<double>(type: "float", nullable: true),
                    MFCC_45 = table.Column<double>(type: "float", nullable: true),
                    MFCC_46 = table.Column<double>(type: "float", nullable: true),
                    MFCC_47 = table.Column<double>(type: "float", nullable: true),
                    MFCC_48 = table.Column<double>(type: "float", nullable: true),
                    MFCC_5 = table.Column<double>(type: "float", nullable: true),
                    MFCC_6 = table.Column<double>(type: "float", nullable: true),
                    MFCC_7 = table.Column<double>(type: "float", nullable: true),
                    MFCC_8 = table.Column<double>(type: "float", nullable: true),
                    MFCC_9 = table.Column<double>(type: "float", nullable: true),
                    Spectral_contrast_1 = table.Column<double>(type: "float", nullable: true),
                    Spectral_contrast_2 = table.Column<double>(type: "float", nullable: true),
                    Spectral_contrast_3 = table.Column<double>(type: "float", nullable: true),
                    Spectral_contrast_4 = table.Column<double>(type: "float", nullable: true),
                    Spectral_contrast_5 = table.Column<double>(type: "float", nullable: true),
                    Spectral_contrast_6 = table.Column<double>(type: "float", nullable: true),
                    Spectral_contrast_7 = table.Column<double>(type: "float", nullable: true),
                    Tonnetz_1 = table.Column<double>(type: "float", nullable: true),
                    Tonnetz_2 = table.Column<double>(type: "float", nullable: true),
                    Tonnetz_3 = table.Column<double>(type: "float", nullable: true),
                    Tonnetz_4 = table.Column<double>(type: "float", nullable: true),
                    Tonnetz_5 = table.Column<double>(type: "float", nullable: true),
                    Tonnetz_6 = table.Column<double>(type: "float", nullable: true),
                    ZCR = table.Column<double>(type: "float", nullable: true),
                    entropy_energy = table.Column<double>(type: "float", nullable: true),
                    spectral_bandwith = table.Column<double>(type: "float", nullable: true),
                    spectral_centroid = table.Column<double>(type: "float", nullable: true),
                    spectral_rollOff_max = table.Column<double>(type: "float", nullable: true),
                    spectral_rollOff_min = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AudioFeatures", x => x.TrackId);
                    table.ForeignKey(
                        name: "FK_AudioFeatures_Tracks_TrackId",
                        column: x => x.TrackId,
                        principalTable: "Tracks",
                        principalColumn: "TrackId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LyricsFeatures",
                columns: table => new
                {
                    TrackId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MeanSyllablesWord = table.Column<double>(type: "float", nullable: true),
                    MeanWordsSentence = table.Column<double>(type: "float", nullable: true),
                    NSentences = table.Column<int>(type: "int", nullable: true),
                    NWords = table.Column<int>(type: "int", nullable: true),
                    SentenceSimilarity = table.Column<double>(type: "float", nullable: true),
                    VocabularyWealth = table.Column<double>(type: "float", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LyricsFeatures", x => x.TrackId);
                    table.ForeignKey(
                        name: "FK_LyricsFeatures_Tracks_TrackId",
                        column: x => x.TrackId,
                        principalTable: "Tracks",
                        principalColumn: "TrackId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TrackArtists",
                columns: table => new
                {
                    TrackId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ArtistId = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrackArtists", x => new { x.TrackId, x.ArtistId });
                    table.ForeignKey(
                        name: "FK_TrackArtists_Artists_ArtistId",
                        column: x => x.ArtistId,
                        principalTable: "Artists",
                        principalColumn: "ArtistId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrackArtists_Tracks_TrackId",
                        column: x => x.TrackId,
                        principalTable: "Tracks",
                        principalColumn: "TrackId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Albums_ArtistId",
                table: "Albums",
                column: "ArtistId");

            migrationBuilder.CreateIndex(
                name: "IX_TrackArtists_ArtistId",
                table: "TrackArtists",
                column: "ArtistId");

            migrationBuilder.CreateIndex(
                name: "IX_Tracks_AlbumId",
                table: "Tracks",
                column: "AlbumId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AudioFeatures");

            migrationBuilder.DropTable(
                name: "LyricsFeatures");

            migrationBuilder.DropTable(
                name: "TrackArtists");

            migrationBuilder.DropTable(
                name: "Tracks");

            migrationBuilder.DropTable(
                name: "Albums");

            migrationBuilder.DropTable(
                name: "Artists");
        }
    }
}
