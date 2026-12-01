package com.thunderstar.city_builder.database;

import com.google.gson.Gson;
import com.google.gson.JsonObject;
import com.google.gson.JsonParser;
import com.thunderstar.city_builder.Main;
import com.thunderstar.city_builder.connection.PlayerData;
import com.thunderstar.city_builder.ui.GuiApp;
import org.jspecify.annotations.NonNull;

import java.sql.*;
import java.util.ArrayList;
import java.util.Date;
import java.util.List;

public class Database {
    public static final String URL = "jdbc:sqlite:data/database.db";

    private static final String GET_USER_BY_EMAIL_STMT = "SELECT * FROM data WHERE email = ?";
    private static final String GET_USER_BY_ID_STMT = "SELECT * FROM data WHERE id = ?";
    private static final String GET_ALL_USERS_STMT = "SELECT * FROM data";
    private static final String REGISTER_NEW_USER_STMT = "INSERT INTO data (email, password, username, tileData, resourceData) VALUES (?, ?, ?, ?, ?)";


    public static void init() throws SQLException {
        Connection conn = DriverManager.getConnection(URL);
        Statement stmt = conn.createStatement();

        stmt.execute("CREATE TABLE IF NOT EXISTS data (" +
                "id INTEGER PRIMARY KEY, email TEXT NOT NULL UNIQUE, password TEXT NOT NULL, " +
                "username TEXT NOT NULL, tileData TEXT, resourceData TEXT)");

        stmt.close();
        conn.close();
    }


    public static List<String> getAllTableNames() throws SQLException {
        List<String> tables = new ArrayList<>();

        Connection conn = DriverManager.getConnection(URL);
        DatabaseMetaData meta = conn.getMetaData();
        ResultSet rs = meta.getTables(null, null, "%", new String[]{"TABLE"});

        while (rs.next()) {
            tables.add(rs.getString("TABLE_NAME"));
        }

        rs.close();
        conn.close();

        return tables;
    }


    public static UserData GetUserByEmail(String email) throws SQLException {
        UserData result = null;

        Connection conn = DriverManager.getConnection(URL);
        PreparedStatement stmt = conn.prepareStatement(GET_USER_BY_EMAIL_STMT);

        stmt.setString(1, email);

        ResultSet rset = stmt.executeQuery();

        if (rset.next()) {
            result = new UserData(
                    rset.getInt("id"),
                    rset.getString("email"),
                    rset.getString("password"),
                    rset.getString("username"),
                    JsonParser.parseString(rset.getString("tileData")).getAsJsonObject(),
                    JsonParser.parseString(rset.getString("resourceData")).getAsJsonObject()
            );
        }

        rset.close();
        stmt.close();
        conn.close();

        return result;
    }

    public static UserData RegisterNewUser(String email, String passwordHash, String username) throws SQLException {
        UserData result = null;

        Connection conn = DriverManager.getConnection(URL);
        PreparedStatement stmt = conn.prepareStatement(REGISTER_NEW_USER_STMT);

        stmt.setString(1, email);
        stmt.setString(2, passwordHash);
        stmt.setString(3, username);
        stmt.setString(4, new PlayerData.TileData().toString());
        stmt.setString(5, new PlayerData.ResourceData(new Date().getTime(), 0, 100, 0, 0, 5, 0, 0).toString());

        GuiApp.instance.log(String.valueOf(stmt.execute()));

        stmt.close();

        stmt = conn.prepareStatement(GET_USER_BY_EMAIL_STMT);

        stmt.setString(1, email);

        ResultSet rset = stmt.executeQuery();

        if (rset.next()) {
            result = new UserData(
                    rset.getInt("id"),
                    rset.getString("email"),
                    rset.getString("password"),
                    rset.getString("username"),
                    JsonParser.parseString(rset.getString("tileData")).getAsJsonObject(),
                    JsonParser.parseString(rset.getString("resourceData")).getAsJsonObject()
            );
        }

        rset.close();
        stmt.close();
        conn.close();

        return result;
    }

    public static UserData[] GetAllUsers() throws SQLException {
        List<UserData> results = new ArrayList<>();

        Connection conn = DriverManager.getConnection(URL);
        PreparedStatement stmt = conn.prepareStatement(GET_ALL_USERS_STMT);

        ResultSet rset = stmt.executeQuery();

        while (rset.next()) {
            results.add(new UserData(
                    rset.getInt("id"),
                    rset.getString("email"),
                    rset.getString("password"),
                    rset.getString("username"),
                    JsonParser.parseString(rset.getString("tileData")).getAsJsonObject(),
                    JsonParser.parseString(rset.getString("resourceData")).getAsJsonObject()
            ));
        }

        rset.close();
        stmt.close();
        conn.close();

        return results.toArray(new UserData[0]);
    }

    public record UserData(
            int id,
            String email,
            String passwordHash,
            String username,
            JsonObject tileData,
            JsonObject resourceData
    ) {
        @Override @NonNull
        public String toString() {
            return Main.GSON.toJson(this);
        }
    }
}
