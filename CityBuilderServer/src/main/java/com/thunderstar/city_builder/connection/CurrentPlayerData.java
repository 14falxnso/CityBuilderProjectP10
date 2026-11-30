package com.thunderstar.city_builder.connection;

import com.google.gson.JsonObject;
import com.thunderstar.city_builder.config.Config;
import com.thunderstar.city_builder.database.Database;
import com.thunderstar.city_builder.ui.GuiApp;
import org.bouncycastle.crypto.generators.Argon2BytesGenerator;
import org.bouncycastle.crypto.params.Argon2Parameters;
import org.jspecify.annotations.NonNull;

import java.math.BigInteger;
import java.nio.Buffer;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.security.SecureRandom;
import java.sql.SQLException;
import java.util.*;

public class CurrentPlayerData {
    private static final SecureRandom rand = new SecureRandom();

    private static final byte[] dhPrime = HexFormat.of().parseHex("FFFFFFFFFFFFFFFFADF85458A2BB4A9AAFDC5620273D3CF1D8B9C583CE2D3695A9E13641146433FBCC939DCE249B3EF97D2FE363630C75D8F681B202AEC4617AD3DF1ED5D5FD65612433F51F5F066ED0856365553DED1AF3B557135E7F57C935984F0C70E0E68B77E2A689DAF3EFE8721DF158A136ADE73530ACCA4F483A797ABC0AB182B324FB61D108A94BB2C8E3FBB96ADAB760D7F4681D4F42A3DE394DF4AE56EDE76372BB190B07A7C8EE0A6D709E02FCE1CDF7E2ECC03404CD28342F619172FE9CE98583FF8E4F1232EEF28183C3FE3B1B4C6FAD733BB5FCBC2EC22005C58EF1837D1683B2C6F34A26C1B2EFFA886B423861285C97FFFFFFFFFFFFFFFF");
    private static final byte[] dhGenerator = { 0x02 };

    private static final Map<Integer, String> keyMap = new HashMap<>();
    private static final Map<Integer, String> userTokenMap = new HashMap<>();

    public static JsonObject GetKeyRequest(JsonObject request) {
        int key_id = request.get("key_id").getAsInt();

        byte[] client_public_key = Base64.getDecoder().decode(request.get("public_key").getAsString());

        JsonObject response = new JsonObject();

        if (keyMap.containsKey(key_id)) {
            response.addProperty("success", false);
        } else {
            response.addProperty("success", true);

            byte[] private_key = new byte[32];
            rand.nextBytes(private_key);

            byte[] server_public_key = ModPow(dhGenerator, private_key, dhPrime, 256);

            byte[] shared_secret = ModPow(client_public_key, private_key, dhPrime, 256);

            MessageDigest sha = null;
            try {
                sha = MessageDigest.getInstance("SHA-256");
            } catch (NoSuchAlgorithmException e) {
                response.remove("success");
                response.addProperty("success", false);

                return response;
            }

            keyMap.put(key_id, Base64.getEncoder().encodeToString(sha.digest(shared_secret)));

            response.addProperty("public_key", Base64.getEncoder().encodeToString(server_public_key));
        }

        return response;
    }

    public static String GetKeyById(int keyId) {
        return keyMap.remove(keyId);
    }


    public static JsonObject SignInRequest(JsonObject obj) {
        String type = obj.get("type").getAsString();
        String email = obj.get("email").getAsString();
        String password = obj.get("password").getAsString();

        byte[] private_key = new byte[32];
        rand.nextBytes(private_key);

        byte[] client_public_key = Base64.getDecoder().decode(obj.get("public_key").getAsString());
        byte[] server_public_key = ModPow(dhGenerator, private_key, dhPrime, 256);

        byte[] shared_secret = ModPow(client_public_key, private_key, dhPrime, 256);

        JsonObject result = new JsonObject();

        Database.UserData user_data = null;

        try {
            user_data = Database.GetUserByEmail(email);
        } catch (SQLException ignored) {}

        switch (type) {
            case "sign_in" -> {
                if (user_data == null) {
                    result.addProperty("success", false);
                    result.addProperty("reason", "account doesn't exist");
                    return result;
                } else {
                    if (CheckPassword(password, user_data.passwordHash())) {
                        MessageDigest sha;
                        try {
                            sha = MessageDigest.getInstance("SHA-256");
                        } catch (NoSuchAlgorithmException e) {
                            result.addProperty("success", false);
                            result.addProperty("reason", "database error");
                            return result;
                        }

                        String token = Base64.getEncoder().encodeToString(sha.digest(shared_secret));

                        userTokenMap.put(user_data.id(), token);

                        result.addProperty("success", true);
                        result.addProperty("user_id", user_data.id());
                        result.addProperty("username", user_data.username());
                        result.addProperty("public_key", Base64.getEncoder().encodeToString(server_public_key));
                        return result;
                    } else {
                        result.addProperty("success", false);
                        result.addProperty("reason", "incorrect password");
                        return result;
                    }
                }
            }
            case "sign_up" -> {
                String username = obj.get("username").getAsString();

                if (user_data != null) {
                    result.addProperty("success", false);
                    result.addProperty("reason", "account already exists");
                    return result;
                } else {
                    try {
                        user_data = Database.RegisterNewUser(email, HashPassword(password), username);

                        GuiApp.instance.log(type);

                        MessageDigest sha;
                        try {
                            sha = MessageDigest.getInstance("SHA-256");
                        } catch (NoSuchAlgorithmException e) {
                            result.addProperty("success", false);
                            result.addProperty("reason", "database error");
                            return result;
                        }

                        String token = Base64.getEncoder().encodeToString(sha.digest(shared_secret));

                        userTokenMap.put(user_data.id(), token);

                        result.addProperty("success", true);
                        result.addProperty("user_id", user_data.id());
                        result.addProperty("username", user_data.username());
                        result.addProperty("public_key", Base64.getEncoder().encodeToString(server_public_key));
                        return result;
                    } catch (SQLException e) {
                        result.addProperty("success", false);
                        result.addProperty("reason", "database error");
                        return result;
                    }
                }
            }
            case null, default -> {
                result.addProperty("success", false);
                result.addProperty("reason", "invalid or null type");
                return result;
            }
        }
    }

    public static JsonObject SignOutRequest(JsonObject obj) {
        int userId = obj.get("userId").getAsInt();

        userTokenMap.remove(userId);

        return new JsonObject();
    }

    public static String GetTokenByUserId(int userId) {
        return userTokenMap.getOrDefault(userId, "");
    }


    private static byte[] ModPow(byte[] base, byte[] power, byte[] mod, int outputBytes) {
        BigInteger baseValue = new BigInteger(1, base);
        BigInteger powerValue = new BigInteger(1, power);
        BigInteger modValue = new BigInteger(1, mod);

        BigInteger result = baseValue.modPow(powerValue, modValue);

        byte[] raw = result.toByteArray();
        byte[] output = new byte[outputBytes];

        int copyLength = Math.min(raw.length, outputBytes);
        System.arraycopy(raw, raw.length - copyLength, output, outputBytes - copyLength, copyLength);

        return output;
    }


    private static String HashPassword(@NonNull String password) {
        byte[] salt = new byte[Config.data.argon2id_salt_length];
        rand.nextBytes(salt);

        byte[] hash = GenerateHash(password.getBytes(StandardCharsets.UTF_8), salt,
                Config.data.argon2id_memory_kb, Config.data.argon2id_itterations, Config.data.argon2id_parallelism);

        String encoded_salt = Base64.getUrlEncoder().withoutPadding().encodeToString(salt);

        String encoded_hash = Base64.getUrlEncoder().withoutPadding().encodeToString(hash);

        return "$argon2id$v=19$m=" + Config.data.argon2id_memory_kb +
                ",t=" + Config.data.argon2id_itterations +
                ",p=" + Config.data.argon2id_parallelism +
                "$" + encoded_salt + "$" + encoded_hash;
    }

    private static boolean CheckPassword(String password, String hash) {
        if (password == null || hash == null) return false;

        try {
            String[] parts = hash.split("\\$", -1);

            if (parts.length != 6 || !parts[1].equals("argon2id") || ! parts[2].equals("v=19")) return false;

            String[] parameters = parts[3].split(",");

            if (parameters.length != 3) return false;

            int memory = Integer.parseInt(parameters[0].substring(2));
            int iterations = Integer.parseInt(parameters[1].substring(2));
            int parallelism = Integer.parseInt(parameters[2].substring(2));

            byte[] salt = Base64.getUrlDecoder().decode(parts[4]);
            byte[] expected_hash = Base64.getUrlDecoder().decode(parts[5]);

            if (salt.length < 16 || salt.length > 64 || expected_hash.length != Config.data.argon2id_hash_length) return false;

            byte[] actual_hash = GenerateHash(password.getBytes(StandardCharsets.UTF_8), salt,
                    memory, iterations, parallelism);

            return MessageDigest.isEqual(expected_hash, actual_hash);
        } catch (Exception ignore) {
            return false;
        }
    }

    private static byte[] GenerateHash(byte[] password, byte[] salt, int memory, int iterations, int parallelism) {
        Argon2Parameters parameters = new Argon2Parameters.Builder(Argon2Parameters.ARGON2_id)
                .withVersion(Argon2Parameters.ARGON2_VERSION_13)
                .withSalt(salt)
                .withMemoryAsKB(memory)
                .withIterations(iterations)
                .withParallelism(parallelism)
                .build();

        Argon2BytesGenerator generator = new Argon2BytesGenerator();
        generator.init(parameters);

        byte[] result = new byte[Config.data.argon2id_hash_length];
        generator.generateBytes(password, result);

        return result;
    }
}
