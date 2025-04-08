import { Client, logger } from "camunda-external-task-client-js";
import axios from "axios";

// Konfigurasi Camunda
const config = { baseUrl: "http://localhost:8080/engine-rest", use: logger };
const client = new Client(config);

// Worker untuk tugas "Get Guest Data"
client.subscribe("get-guest-data", async ({ task, taskService }) => {
  try {
    console.log("🔍 Mengambil data guest...");
    
    // Dummy Data (Ganti dengan API/Database)
    const guestData = {
      idNo: "1328198233",
      requestDateTime: new Date().toISOString(),
      rowVersion: "1"
    };

    // Kirim hasil ke Camunda
    await taskService.complete(task, {
      guestData: { value: JSON.stringify(guestData), type: "String" }
    });

    console.log("✅ Data Guest dikirim ke Camunda:", guestData);
  } catch (error) {
    console.error("❌ Error mengambil data guest:", error.message);
  }
});

// Worker untuk tugas "Add Guest"
client.subscribe("add-guest", async ({ task, taskService }) => {
  try {
    const guestData = JSON.parse(task.variables.get("guestData").value);
    console.log("➕ Menambahkan guest ke database:", guestData);

    // Simulasi API backend untuk insert ke database
    await axios.post("http://localhost:5001/v1/Guest/AddNewGuest", guestData);

    // Selesaikan task di Camunda
    await taskService.complete(task);

    console.log("✅ Guest berhasil ditambahkan.");
  } catch (error) {
    console.error("❌ Error saat menambahkan guest:", error.message);
  }
});
