<template>
  <RouterView />
</template>

<script setup>
import { RouterView } from 'vue-router'
</script>

<style scoped>
body {
    margin: 0;
    min-height: 100vh;
    background: linear-gradient(
        135deg,
        #eef2ff 0%,
        #e0e7ff 50%,
        #c7d2fe 100%
    );
    font-family: 'Segoe UI', sans-serif;
}
</style>