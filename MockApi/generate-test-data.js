
const fs = require("fs");

const filePath = "./db.json";
const database = JSON.parse(fs.readFileSync(filePath, "utf8"));

if (!Array.isArray(database.inspections)) {
    throw new Error("The inspections array was not found.");
}

const targetCount = 500;
const currentCount = database.inspections.length;

if (currentCount >= targetCount) {
    console.log(`Database already contains ${currentCount} inspections.`);
    process.exit(0);
}

const statuses = ["Pending", "In Progress", "Completed"];
const priorities = ["Low", "Medium", "High"];

const additionalCount = targetCount - currentCount;

for (let i = 1; i <= additionalCount; i++) {
    const number = currentCount + i;

    database.inspections.push({
        id: `perf-${String(number).padStart(4, "0")}`,
        Title: `Performance Test Inspection ${number}`,
        SiteName: `Test Site ${((number - 1) % 20) + 1}`,
        Status: statuses[number % statuses.length],
        Priority: priorities[number % priorities.length],
        ScheduledOn: new Date(
            2026, 11, (number % 28) + 1
        ).toISOString(),
        InspectorName: `Inspector ${((number - 1) % 10) + 1}`,
        Notes: `Generated test inspection record ${number}`
    });
}

fs.writeFileSync(
    filePath,
    JSON.stringify(database, null, 2)
);

console.log(
    `Success! Database now contains ${database.inspections.length} inspections.`
);
