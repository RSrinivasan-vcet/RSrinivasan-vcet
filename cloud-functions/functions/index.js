const functions = require("firebase-functions");
const admin = require("firebase-admin");
admin.initializeApp();

function getWeeklyCollection() {
	const now = new Date();
	const oneJan = new Date(now.getFullYear(), 0, 1);
	const dayOfYear = Math.floor((now - oneJan) / 86400000) + 1;
	const week = Math.ceil(dayOfYear / 7);
	return `leaderboards/weekly_${week}_${now.getFullYear()}`;
}

exports.submitScore = functions.https.onCall(async (data, context) => {
	const uid = context.auth?.uid;
	if (!uid) throw new functions.https.HttpsError("unauthenticated", "auth required");
	const score = Number(data.score || 0);
	const name = (data.name || "Player").toString().substring(0, 20);
	if (score < 0) throw new functions.https.HttpsError("invalid-argument", "score");
	const now = Date.now();
	const globalRef = admin.firestore().doc(`leaderboards/global/${uid}`);
	const weeklyRef = admin.firestore().doc(`${getWeeklyCollection()}/${uid}`);
	const updateData = { name, score, updatedAt: now };
	await admin.firestore().runTransaction(async (tx) => {
		const snap = await tx.get(globalRef);
		const best = snap.exists ? (snap.data().score || 0) : 0;
		if (score > best) tx.set(globalRef, updateData);
		const weeklySnap = await tx.get(weeklyRef);
		const wBest = weeklySnap.exists ? (weeklySnap.data().score || 0) : 0;
		if (score > wBest) tx.set(weeklyRef, updateData);
	});
	return { ok: true };
});

exports.getTop = functions.https.onCall(async (data, context) => {
	const weekly = !!data.weekly;
	const coll = weekly ? getWeeklyCollection() : "leaderboards/global";
	const qs = await admin.firestore().collection(coll).orderBy("score", "desc").limit(100).get();
	const entries = qs.docs.map((d) => ({ playerId: d.id, ...d.data() }));
	return { entries };
});

