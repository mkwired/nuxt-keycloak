<template>
  <main class="mx-auto max-w-6xl px-5 py-8 sm:px-6 lg:px-8">
    <section class="mb-6 grid gap-4 lg:grid-cols-[1.4fr_0.8fr]">
      <div class="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <p class="text-sm font-semibold text-accent">Session active</p>
        <h1 class="mt-2 text-3xl font-semibold text-ink">You are signed in</h1>
        <p class="mt-3 max-w-2xl text-sm leading-6 text-muted">
          This protected Nuxt page is available because Keycloak authentication has created a server-side session.
        </p>
      </div>

      <div class="rounded-lg border border-slate-200 bg-white p-6 shadow-sm">
        <p class="text-sm font-medium text-muted">Keycloak subject</p>
        <p class="mt-2 break-all text-lg font-semibold text-ink">
          {{ sessionId }}
        </p>
      </div>
    </section>

    <section class="grid gap-4 md:grid-cols-3">
      <div class="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <p class="text-sm font-medium text-muted">Provider</p>
        <p class="mt-2 text-xl font-semibold text-ink">Keycloak</p>
      </div>
      <div class="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <p class="text-sm font-medium text-muted">Realm</p>
        <p class="mt-2 text-xl font-semibold text-ink">myrealm</p>
      </div>
      <div class="rounded-lg border border-slate-200 bg-white p-5 shadow-sm">
        <p class="text-sm font-medium text-muted">Status</p>
        <p class="mt-2 text-xl font-semibold text-accent">Authenticated</p>
      </div>
    </section>

    <section class="mt-6 rounded-lg border border-slate-200 bg-white shadow-sm">
      <div class="border-b border-slate-200 px-5 py-4">
        <h2 class="text-base font-semibold text-ink">Session payload</h2>
      </div>
      <pre class="max-h-[28rem] overflow-auto p-5 text-sm leading-6 text-slate-700">{{ formattedUser }}</pre>
    </section>
  </main>
</template>

<script setup lang="ts">
const { user } = useUserSession()

const sessionId = computed(() => {
  const sessionUser = user.value as Record<string, unknown> | null
  return String(sessionUser?.keycloakId || sessionUser?.sub || 'Unknown')
})

const formattedUser = computed(() => JSON.stringify(user.value, null, 2))
</script>
