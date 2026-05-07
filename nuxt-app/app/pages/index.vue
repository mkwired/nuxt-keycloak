<template>
    <div>
      <pre class="bg-gray-100 p-4 rounded mt-4 text-sm text-gray-700">
{{ user }}
        </pre>
    </div>
</template>

<script setup lang="ts">
const { loggedIn, user } = useUserSession()
</script>

<style scoped>

</style>S