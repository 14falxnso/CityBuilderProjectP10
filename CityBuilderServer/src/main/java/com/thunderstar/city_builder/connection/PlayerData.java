package com.thunderstar.city_builder.connection;

import com.thunderstar.city_builder.Main;
import com.thunderstar.city_builder.config.Config;
import org.jspecify.annotations.NonNull;

public class PlayerData {
    public record ResourceData(
            long lastUpdate,
            long food,
            long wood,
            long metal,
            long stone,
            long population,
            long level,
            long experience
    ) {
        @Override @NonNull
        public String toString() {
            return Main.GSON.toJson(this);
        }
    }

    public static class TileData {
        Tile[][] grid = new Tile[Config.data.gridSize][Config.data.gridSize];

        @Override @NonNull
        public String toString() {
            return Main.GSON.toJson(this);
        }
    }

    public static class Tile {
        String type;
        int level;
        long cooldown;
    }
}
